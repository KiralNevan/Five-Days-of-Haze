using System;
using FiveDaysOfHaze.Documents;
using UnityEngine;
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

        public event Action ApproveRequested;
        public event Action RejectRequested;
        public event Action CloseRequested;

        private void Awake()
        {
            if (approveButton != null)
            {
                approveButton.onClick.AddListener(OnApproveClicked);
            }

            if (rejectButton != null)
            {
                rejectButton.onClick.AddListener(OnRejectClicked);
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
                meta1.text = "Nomor : " + document.Id + "/BPBD-BTT/VII/2025";
            }

            if (meta2 != null)
            {
                meta2.text = "Lamp. : 1 (satu) Berkas Rencana Anggaran (RAB)";
            }

            if (foot != null)
            {
                foot.text = "BERKAS " + index + " DARI " + total + "  \u2022  TEKAN ESC UNTUK KEMBALI KE MEJA";
            }

            if (approveConsequence != null)
            {
                approveConsequence.text = approvePreview;
            }

            if (rejectConsequence != null)
            {
                rejectConsequence.text = rejectPreview;
            }

            SetDecisionButtons(true);
        }

        public void ShowEmpty()
        {
            if (title != null)
            {
                title.text = "BERKAS SELESAI DIPROSES";
            }

            if (body != null)
            {
                body.text = "Seluruh dokumen dan surat permohonan hari ini sudah selesai diverifikasi dan disimpan ke map arsip dinas.\n\nTekan ESC untuk kembali ke meja kerja.";
            }

            if (meta1 != null)
            {
                meta1.text = string.Empty;
            }

            if (meta2 != null)
            {
                meta2.text = string.Empty;
            }

            if (foot != null)
            {
                foot.text = "MAP ARSIP LENGKAP  \u2022  TEKAN ESC UNTUK KEMBALI KE MEJA";
            }

            if (approveConsequence != null)
            {
                approveConsequence.text = string.Empty;
            }

            if (rejectConsequence != null)
            {
                rejectConsequence.text = string.Empty;
            }

            SetDecisionButtons(false);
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
