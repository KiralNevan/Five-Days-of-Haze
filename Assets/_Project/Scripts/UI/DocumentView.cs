using System;
using FiveDaysOfHaze.Documents;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FiveDaysOfHaze.UI
{
    public sealed class DocumentView : MonoBehaviour
    {
        [SerializeField] private Text title;
        [SerializeField] private Text body;
        [SerializeField] private Text meta1;
        [SerializeField] private Text meta2;
        [SerializeField] private Text foot;
        [SerializeField] private Text approveConsequence;
        [SerializeField] private Text rejectConsequence;
        [SerializeField] private Button approveButton;
        [SerializeField] private Button rejectButton;
        [SerializeField] private Button closeButton;

        private static readonly Color IdleStampInk = new Color(0.39f, 0.44f, 0.50f, 0.60f);
        private static readonly Color IdleStampBg = new Color(0.93f, 0.92f, 0.89f, 0.25f);
        private static readonly Color ApproveStampInk = new Color(0.08f, 0.28f, 0.52f, 0.95f);
        private static readonly Color ApproveStampBg = new Color(0.08f, 0.28f, 0.52f, 0.06f);
        private static readonly Color RejectStampInk = new Color(0.62f, 0.13f, 0.13f, 0.95f);
        private static readonly Color RejectStampBg = new Color(0.62f, 0.13f, 0.13f, 0.06f);

        private Transform stampRoot;
        private Text stampText;
        private Image stampBg;
        private Image[] stampBorders;
        private GameObject[] signatureElements;

        public event Action ApproveRequested;
        public event Action RejectRequested;
        public event Action CloseRequested;

        private void Awake()
        {
            CachePaperVisuals();

            if (approveButton != null)
            {
                approveButton.onClick.AddListener(OnApproveClicked);
                BindHover(approveButton.gameObject, () => SetStampPreview(true, true), ResetStampIdle);
            }

            if (rejectButton != null)
            {
                rejectButton.onClick.AddListener(OnRejectClicked);
                BindHover(rejectButton.gameObject, () => SetStampPreview(true, false), ResetStampIdle);
            }

            if (closeButton != null)
            {
                closeButton.onClick.AddListener(OnCloseClicked);
            }
        }

        private void OnDestroy()
        {
            if (approveButton != null)
            {
                approveButton.onClick.RemoveListener(OnApproveClicked);
            }

            if (rejectButton != null)
            {
                rejectButton.onClick.RemoveListener(OnRejectClicked);
            }

            if (closeButton != null)
            {
                closeButton.onClick.RemoveListener(OnCloseClicked);
            }
        }

        public void Show(DocumentDefinition document, int index, int total, string approvePreview, string rejectPreview)
        {
            if (document == null)
            {
                ShowEmpty();
                return;
            }

            if (title != null)
            {
                title.text = document.Title;
            }

            if (body != null)
            {
                body.text = document.BodyText;
            }

            if (meta1 != null)
            {
                meta1.text = "Nomor : " + FormatOfficialNumber(document, index);
            }

            if (meta2 != null)
            {
                meta2.text = "Lamp. : 1 (satu) Berkas Rencana Anggaran (RAB)";
            }

            if (foot != null)
            {
                foot.text = "Berkas " + index + " dari " + total + "  \u2022  Tekan Esc untuk kembali ke meja";
            }

            if (approveConsequence != null)
            {
                approveConsequence.text = approvePreview;
            }

            if (rejectConsequence != null)
            {
                rejectConsequence.text = rejectPreview;
            }

            SetSignatureVisible(true);
            SetStampVisible(true);
            ResetStampIdle();
            SetDecisionButtons(true);
        }

        public void ShowEmpty()
        {
            if (title != null)
            {
                title.text = "Seluruh Berkas Selesai Diproses";
            }

            if (body != null)
            {
                body.text = "Semua surat permohonan dan kuitansi pada shift ini telah selesai diverifikasi dan disimpan ke map arsip dinas.\n\nTekan Esc untuk kembali ke meja kerja.";
            }

            if (meta1 != null)
            {
                meta1.text = "Status : Arsip Hari Ini Lengkap";
            }

            if (meta2 != null)
            {
                meta2.text = string.Empty;
            }

            if (foot != null)
            {
                foot.text = "Map arsip lengkap  \u2022  Tekan Esc untuk kembali ke meja";
            }

            if (approveConsequence != null)
            {
                approveConsequence.text = string.Empty;
            }

            if (rejectConsequence != null)
            {
                rejectConsequence.text = string.Empty;
            }

            SetSignatureVisible(false);
            SetStampVisible(false);
            SetDecisionButtons(false);
        }

        private void CachePaperVisuals()
        {
            Transform paper = transform.Find("Document_Paper");
            if (paper == null)
            {
                return;
            }

            stampRoot = paper.Find("Stamp_Diterima");
            if (stampRoot != null)
            {
                Transform txtTransform = stampRoot.Find("Stamp_Text");
                if (txtTransform != null)
                {
                    stampText = txtTransform.GetComponent<Text>();
                }

                Transform bgTransform = stampRoot.Find("Stamp_Bg");
                if (bgTransform != null)
                {
                    stampBg = bgTransform.GetComponent<Image>();
                }

                string[] borderNames =
                {
                    "Stamp_TopLine", "Stamp_BottomLine", "Stamp_LeftLine", "Stamp_RightLine",
                    "Stamp_InnerTop", "Stamp_InnerBottom", "Stamp_InnerLeft", "Stamp_InnerRight"
                };

                stampBorders = new Image[borderNames.Length];
                for (var i = 0; i < borderNames.Length; i++)
                {
                    Transform b = stampRoot.Find(borderNames[i]);
                    if (b != null)
                    {
                        stampBorders[i] = b.GetComponent<Image>();
                    }
                }
            }

            string[] signNames = { "Doc_Sign1", "Doc_Sign2", "Doc_SignLine", "Doc_SignName", "Doc_Signature" };
            signatureElements = new GameObject[signNames.Length];
            for (var i = 0; i < signNames.Length; i++)
            {
                Transform s = paper.Find(signNames[i]);
                if (s != null)
                {
                    signatureElements[i] = s.gameObject;
                }
            }
        }

        private void ResetStampIdle()
        {
            SetStampPreview(false, true);
        }

        private void SetStampPreview(bool activePreview, bool approve)
        {
            if (stampRoot == null)
            {
                return;
            }

            Color ink = !activePreview ? IdleStampInk : (approve ? ApproveStampInk : RejectStampInk);
            Color bg = !activePreview ? IdleStampBg : (approve ? ApproveStampBg : RejectStampBg);
            string label = !activePreview ? "KOLOM DISPOSISI\nMENUNGGU PUTUSAN" : (approve ? "DISPOSISI:\nDISETUJUI" : "DISPOSISI:\nDITOLAK");

            if (stampText != null)
            {
                stampText.text = label;
                stampText.color = ink;
            }

            if (stampBg != null)
            {
                stampBg.color = bg;
            }

            if (stampBorders != null)
            {
                for (var i = 0; i < stampBorders.Length; i++)
                {
                    if (stampBorders[i] != null)
                    {
                        stampBorders[i].color = i < 4 ? ink : new Color(ink.r, ink.g, ink.b, ink.a * 0.55f);
                    }
                }
            }
        }

        private void SetStampVisible(bool visible)
        {
            if (stampRoot != null)
            {
                stampRoot.gameObject.SetActive(visible);
            }
        }

        private void SetSignatureVisible(bool visible)
        {
            if (signatureElements == null)
            {
                return;
            }

            for (var i = 0; i < signatureElements.Length; i++)
            {
                if (signatureElements[i] != null)
                {
                    signatureElements[i].SetActive(visible);
                }
            }
        }

        private static void BindHover(GameObject target, Action onEnter, Action onExit)
        {
            EventTrigger trigger = target.GetComponent<EventTrigger>();
            if (trigger == null)
            {
                trigger = target.AddComponent<EventTrigger>();
            }

            var enterEntry = new EventTrigger.Entry { eventID = EventTriggerType.PointerEnter };
            enterEntry.callback.AddListener(_ => onEnter?.Invoke());
            trigger.triggers.Add(enterEntry);

            var exitEntry = new EventTrigger.Entry { eventID = EventTriggerType.PointerExit };
            exitEntry.callback.AddListener(_ => onExit?.Invoke());
            trigger.triggers.Add(exitEntry);
        }

        private static string FormatOfficialNumber(DocumentDefinition document, int index)
        {
            int seq = 46 + Mathf.Max(1, index);
            string kodeJenis;
            switch (document.Type)
            {
                case DocumentType.Receipt:
                    kodeJenis = "KUIT-BTT";
                    break;
                case DocumentType.Memo:
                    kodeJenis = "ND-BTT";
                    break;
                case DocumentType.SealRevocation:
                    kodeJenis = "CABUT-BTT";
                    break;
                case DocumentType.EmergencyRequest:
                    kodeJenis = "DARURAT-BTT";
                    break;
                default:
                    kodeJenis = "BPBD-BTT";
                    break;
            }

            return seq.ToString("000") + "/" + kodeJenis + "/BPBD/VII/2025";
        }

        private void SetDecisionButtons(bool visible)
        {
            if (approveButton != null)
            {
                approveButton.gameObject.SetActive(visible);
            }

            if (rejectButton != null)
            {
                rejectButton.gameObject.SetActive(visible);
            }
        }

        private void OnApproveClicked()
        {
            ApproveRequested?.Invoke();
        }

        private void OnRejectClicked()
        {
            RejectRequested?.Invoke();
        }

        private void OnCloseClicked()
        {
            CloseRequested?.Invoke();
        }
    }
}
