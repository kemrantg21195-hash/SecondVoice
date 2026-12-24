using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Interaction
{
    public class InteractionView : MonoBehaviour
    {
        [SerializeField] private GameObject m_root;
        [SerializeField] private Image m_iconImage;
        [SerializeField] private TMP_Text m_actionText;
        [SerializeField] private TMP_Text m_keyText;
        [SerializeField] private string m_keyLabel = "E";

        private void Awake()
        {
            if (m_keyText != null)
            {
                m_keyText.text = m_keyLabel;
            }

            Hide();
        }

        public void Show(string actionText)
        {
            if (m_actionText != null)
            {
                m_actionText.text = actionText;
            }

            if (m_root != null)
            {
                m_root.SetActive(true);
            }
        }

        public void Hide()
        {
            if (m_root != null)
            {
                m_root.SetActive(false);
            }
        }
    }
}