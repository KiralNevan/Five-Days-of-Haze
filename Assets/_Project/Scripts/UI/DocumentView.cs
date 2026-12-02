using System;
using System.Collections;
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

        private static readonly Color IdleStampInk = new Color(0.32f, 0.38f, 0.48f, 0.42f);
        private static readonly Color ApproveStampInk = new Color(0.24f, 0.14f, 0.54f, 0.90f);
        private static readonly Color RejectStampInk = new Color(0.68f, 0.12f, 0.12f, 0.92f);

        private Transform stampRoot;
        private RectTransform paperRect;
        private Vector2 paperBasePos;
        private Vector3 stampBaseScale = Vector3.one;
        private Quaternion stampBaseRot = Quaternion.identity;
        private Text stampText;
        private Image stampCircle;
        private Image stampBg;
        private Image[] stampBorders;
        private GameObject[] signatureElements;
        private DecisionReasonPanel reasonPanel;
        private Coroutine stampAnimation;

        public event Action ApproveRequested;
        public event Action RejectRequested;
        public event Action CloseRequested;
        public event Action StampImpact;

        public string LastDecisionReason { get; private set; }

        private void Awake()
        {
            OfficeDocumentTheme.Apply(transform, approveButton, rejectButton, closeButton);
            CachePaperVisuals();
            Font font = OfficeDocumentTheme.GetTimesRegular(transform);
            Font bold = OfficeDocumentTheme.GetTimesBold(transform);
            reasonPanel = DecisionReasonPanel.Attach(transform, font, bold);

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

        public void Show(DocumentDefinition document, int index, int total, string approvePreview, string rejectPreview, string letterDate = null)
        {
            if (document == null)
            {
                ShowEmpty();
                return;
            }

            if (title != null)
            {
                title.text = "Perihal      :   " + document.Title + "\n                      Penanganan Darurat Karhutla";
            }

            if (body != null)
            {
                body.text = FormatOfficialLetterBody(document, letterDate);
            }

            if (meta1 != null)
            {
                meta1.text = "Nomor       :   " + FormatOfficialNumber(document, index);
            }

            if (meta2 != null)
            {
                meta2.text = string.Empty;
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

            LastDecisionReason = null;
            StopStampAnimation();
            reasonPanel?.Hide();
            BindButtons();
            OfficeDocumentTheme.SetBodyLayout(transform, true);
            SetSignatureVisible(true);
            SetStampVisible(true);
            ResetStampIdle();
            SetDecisionButtons(true);
        }

        public void ShowEmpty()
        {
            if (title != null)
            {
                title.text = "Perihal     : Seluruh Berkas Selesai Diproses";
            }

            if (body != null)
            {
                body.text = "Semua surat permohonan dan kuitansi pada shift ini telah selesai diverifikasi dan disimpan ke map arsip dinas.\n\nTekan Esc untuk kembali ke meja kerja.";
            }

            if (meta1 != null)
            {
                meta1.text = "Status      : Arsip Hari Ini Lengkap";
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

            LastDecisionReason = null;
            StopStampAnimation();
            reasonPanel?.Hide();
            OfficeDocumentTheme.SetBodyLayout(transform, false);
            SetSignatureVisible(false);
            SetStampVisible(false);
            SetDecisionButtons(false);
        }

        public void ShowLocked(int minuteOfDay)
        {
            var hour = Mathf.Clamp(minuteOfDay / 60, 0, 23);
            var minute = Mathf.Clamp(minuteOfDay % 60, 0, 59);
            var time = hour.ToString("00") + ":" + minute.ToString("00");

            if (title != null)
            {
                title.text = "Perihal     : Menunggu Berkas Diantar";
            }

            if (body != null)
            {
                body.text = "Berkas berikutnya akan diantar Bu Ratna ke meja Anda sekitar pukul " + time + " WIB.\n\n" +
                            "Gunakan waktu untuk memantau hotspot, membaca arsip, atau menyiapkan laporan harian.\n\n" +
                            "Tekan Esc untuk kembali ke meja kerja.";
            }

            if (meta1 != null)
            {
                meta1.text = "Status      : Menunggu Bu Ratna";
            }

            if (meta2 != null)
            {
                meta2.text = "Jadwal      : " + time + " WIB";
            }

            if (foot != null)
            {
                foot.text = "Berkas belum di meja  \u2022  Tekan Esc untuk kembali ke meja";
            }

            if (approveConsequence != null)
            {
                approveConsequence.text = string.Empty;
            }

            if (rejectConsequence != null)
            {
                rejectConsequence.text = string.Empty;
            }

            LastDecisionReason = null;
            StopStampAnimation();
            reasonPanel?.Hide();
            OfficeDocumentTheme.SetBodyLayout(transform, false);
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

            paperRect = paper as RectTransform;
            if (paperRect != null)
            {
                paperBasePos = paperRect.anchoredPosition;
            }

            stampRoot = paper.Find("Stamp_Diterima");
            if (stampRoot != null)
            {
                stampBaseScale = stampRoot.localScale;
                stampBaseRot = stampRoot.localRotation;
                Transform txtTransform = stampRoot.Find("Stamp_Text");
                if (txtTransform != null)
                {
                    stampText = txtTransform.GetComponent<Text>();
                }

                Transform circleTransform = stampRoot.Find("Stamp_CircleImg");
                if (circleTransform != null)
                {
                    stampCircle = circleTransform.GetComponent<Image>();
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

            string[] signNames = { "Doc_Sign1", "Doc_Sign2", "Doc_SignLine", "Doc_SignName", "Doc_Signature", "Doc_Recipient", "Doc_Tembusan", "Doc_TembusanLine", "Doc_Divider" };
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
            string label = !activePreview ? "BPBD KALTENG\nMENUNGGU\nDISPOSISI" : (approve ? "BPBD KALTENG\nDISETUJUI\nPPK" : "BPBD KALTENG\nDITOLAK\nPPK");

            if (stampText != null)
            {
                stampText.text = label;
                stampText.color = ink;
            }

            if (stampCircle != null)
            {
                stampCircle.color = ink;
            }

            if (stampBg != null)
            {
                stampBg.color = Color.clear;
            }

            if (stampBorders != null)
            {
                for (var i = 0; i < stampBorders.Length; i++)
                {
                    if (stampBorders[i] != null)
                    {
                        stampBorders[i].color = Color.clear;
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

            return seq.ToString("000") + " / " + kodeJenis + " / VII / 2025";
        }

        private static string FormatOfficialLetterBody(DocumentDefinition document, string letterDate)
        {
            string raw = document.BodyText ?? string.Empty;
            string sender = "Satuan Pelaksana Lapangan BPBD";
            string detail = raw;

            int dariIdx = raw.IndexOf("Dari:", StringComparison.OrdinalIgnoreCase);
            int perihalIdx = raw.IndexOf("Perihal:", StringComparison.OrdinalIgnoreCase);
            if (dariIdx >= 0 && perihalIdx > dariIdx)
            {
                sender = raw.Substring(dariIdx + 5, perihalIdx - (dariIdx + 5)).Trim().TrimEnd('.');
                detail = raw.Substring(perihalIdx + 8).Trim();
            }

            string nominal = document.AmountRupiah > 0
                ? "Rp " + document.AmountRupiah.ToString("N0", System.Globalization.CultureInfo.GetCultureInfo("id-ID")) + ",-"
                : "Sesuai Rencana Anggaran Biaya (RAB)";

            string line1 = detail;
            string line2 = string.Empty;
            int dotIdx = detail.IndexOf(". ", StringComparison.Ordinal);
            if (dotIdx > 0 && dotIdx < detail.Length - 2)
            {
                line1 = detail.Substring(0, dotIdx + 1).Trim();
                line2 = detail.Substring(dotIdx + 2).Trim();
            }

            string uraianBlock = "        Uraian & Audit   :   " + line1;
            if (!string.IsNullOrEmpty(line2))
            {
                uraianBlock += "\n                                      " + line2;
            }

            return "        Sehubungan dengan pelaksanaan operasi tanggap darurat bencana kabut asap dan kebakaran hutan/lahan (Karhutla) di wilayah Provinsi Kalimantan Tengah, bersama ini Badan Penanggulangan Bencana Daerah menyampaikan berkas permohonan pengesahan anggaran pada:\n\n"
                + "        Hari, Tanggal     :   " + (string.IsNullOrEmpty(letterDate) ? "Senin, 14 Juli 2025" : letterDate) + "\n"
                + "        Pengaju / Unit    :   " + sender + "\n"
                + "        Nilai Pengajuan  :   " + nominal + "\n"
                + uraianBlock + "\n\n"
                + "        Demikian atas perhatian dan ketetapan Bapak/Ibu Pejabat Pembuat Komitmen, kami sampaikan terima kasih.";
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

        private void BindButtons()
        {
            if (approveButton != null)
            {
                approveButton.onClick.RemoveListener(OnApproveClicked);
                approveButton.onClick.AddListener(OnApproveClicked);
            }

            if (rejectButton != null)
            {
                rejectButton.onClick.RemoveListener(OnRejectClicked);
                rejectButton.onClick.AddListener(OnRejectClicked);
            }

            if (closeButton != null)
            {
                closeButton.onClick.RemoveListener(OnCloseClicked);
                closeButton.onClick.AddListener(OnCloseClicked);
            }
        }

        private void OnDisable()
        {
            StopStampAnimation();
        }

        private void OnApproveClicked()
        {
            if (stampAnimation != null)
            {
                return;
            }

            if (reasonPanel == null)
            {
                LastDecisionReason = "Tanpa alasan";
                StartStampThenInvoke(true, ApproveRequested);
                return;
            }

            reasonPanel.Show(true, reason =>
            {
                LastDecisionReason = reason;
                StartStampThenInvoke(true, ApproveRequested);
            });
        }

        private void OnRejectClicked()
        {
            if (stampAnimation != null)
            {
                return;
            }

            if (reasonPanel == null)
            {
                LastDecisionReason = "Tanpa alasan";
                StartStampThenInvoke(false, RejectRequested);
                return;
            }

            reasonPanel.Show(false, reason =>
            {
                LastDecisionReason = reason;
                StartStampThenInvoke(false, RejectRequested);
            });
        }

        private void StartStampThenInvoke(bool approve, Action callback)
        {
            if (!gameObject.activeInHierarchy || stampRoot == null)
            {
                StampImpact?.Invoke();
                callback?.Invoke();
                return;
            }

            StopStampAnimation();
            stampAnimation = StartCoroutine(PlayStampSlam(approve, callback));
        }

        private void StopStampAnimation()
        {
            if (stampAnimation != null)
            {
                StopCoroutine(stampAnimation);
                stampAnimation = null;
            }

            if (stampRoot != null)
            {
                stampRoot.localScale = stampBaseScale;
                stampRoot.localRotation = stampBaseRot;
            }

            if (paperRect != null)
            {
                paperRect.anchoredPosition = paperBasePos;
            }
        }

        private IEnumerator PlayStampSlam(bool approve, Action callback)
        {
            SetDecisionButtons(false);
            SetStampVisible(true);
            SetStampPreview(true, approve);

            Quaternion targetRot = stampBaseRot * Quaternion.Euler(0f, 0f, approve ? -6f : 7f);
            Vector3 startScale = stampBaseScale * 2.15f;
            Vector3 squashScale = stampBaseScale * 0.92f;

            // Phase 1: Snappy downward slam onto paper
            const float slamDuration = 0.09f;
            float elapsed = 0f;
            while (elapsed < slamDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / slamDuration);
                float eased = t * t * t;
                stampRoot.localScale = Vector3.Lerp(startScale, squashScale, eased);
                stampRoot.localRotation = Quaternion.Slerp(stampBaseRot, targetRot, eased);
                yield return null;
            }

            // Moment of physical impact: stamp SFX + subtle paper jolt
            StampImpact?.Invoke();
            if (paperRect != null)
            {
                paperRect.anchoredPosition = paperBasePos + new Vector2(0f, -5f);
            }

            // Phase 2: Quick recoil settle
            const float settleDuration = 0.08f;
            elapsed = 0f;
            while (elapsed < settleDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / settleDuration);
                stampRoot.localScale = Vector3.Lerp(squashScale, stampBaseScale, t);
                if (paperRect != null)
                {
                    paperRect.anchoredPosition = Vector2.Lerp(paperBasePos + new Vector2(0f, -5f), paperBasePos, t);
                }

                yield return null;
            }

            stampRoot.localScale = stampBaseScale;
            stampRoot.localRotation = targetRot;
            if (paperRect != null)
            {
                paperRect.anchoredPosition = paperBasePos;
            }

            // Phase 3: Brief visual hold so player clearly sees the stamped seal
            yield return new WaitForSecondsRealtime(0.24f);

            stampRoot.localRotation = stampBaseRot;
            stampAnimation = null;
            callback?.Invoke();
        }

        private void OnCloseClicked()
        {
            StopStampAnimation();
            reasonPanel?.Hide();
            CloseRequested?.Invoke();
        }
    }
}
