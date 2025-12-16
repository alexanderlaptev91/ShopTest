using System.Collections;
using HCCodeClient.Core;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace HCCodeClient.Shop
{
    public class ShopDetailController: MonoBehaviour
    {
        [SerializeField] private Button _backButton;
        [SerializeField] private BundleView _bundleView;

        private void Start()
        {
            _backButton.onClick.AddListener(BackButton);
            _bundleView.Setup(CurrentBundleData().BundleName, null, BuyBundleClick);
            CheckBuyView();
            PlayerData.Instance.OnDataChanged += OnPlayerDataChanged;
        }

        private void BuyBundleClick(BundleView view)
        {
            StartCoroutine(WaitBundleClick(view));
        }

        private IEnumerator WaitBundleClick(BundleView view)
        {
            view.EnableButtonForServer(true);
            yield return new WaitForSeconds(3f);
            view.EnableButtonForServer(false);
            
            var bundleData = CurrentBundleData();
            if (!bundleData.CanPurchase()) yield break;

            bundleData.Purchase();
        }

        private void BackButton() => SceneManager.LoadScene("MainScene");

        private void OnPlayerDataChanged(string key, object value)
        {
            CheckBuyView();
        }

        private void OnDestroy()
        {
            if (PlayerData.Instance != null)
            {
                PlayerData.Instance.OnDataChanged -= OnPlayerDataChanged;
            }
        }

        private ShopBundleData CurrentBundleData() => PlayerData.Instance.GetData<ShopBundleData>(ShopKeys.ShopSaveKey);
        
        private void CheckBuyView()
        {
            _bundleView.EnableBuyButton(CurrentBundleData().CanPurchase());
        }
    }
}