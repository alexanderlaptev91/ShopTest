using System.Collections;
using System.Collections.Generic;
using HCCodeClient.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace HCCodeClient.Shop
{
    public class ShopController: MonoBehaviour
    {
        [SerializeField] private ShopBundleData[] _shopBundleData;
        [SerializeField] private Transform _shopContainer;
        [SerializeField] private BundleView _prefabBundleView;

        private Dictionary<BundleView, ShopBundleData> _bundleViews;
        private void Start()
        {
            _bundleViews = new Dictionary<BundleView, ShopBundleData>();
            foreach (var bundleData in _shopBundleData)
            {
                var bundleView = Instantiate(_prefabBundleView, _shopContainer);
                bundleView.Setup(bundleData.BundleName, InfoBundleClick, BuyBundleClick);
                _bundleViews[bundleView] = bundleData;
            }
            
            CheckBuyViews();
            PlayerData.Instance.OnDataChanged += OnPlayerDataChanged;
        }

        private void OnPlayerDataChanged(string key, object value)
        {
            CheckBuyViews();
        }

        private void OnDestroy()
        {
            if (PlayerData.Instance != null)
            {
                PlayerData.Instance.OnDataChanged -= OnPlayerDataChanged;
            }
        }
        
        private void InfoBundleClick(BundleView view)
        {
            var bundleData = _bundleViews[view];
            PlayerData.Instance.SetData(ShopKeys.ShopSaveKey, bundleData);
            SceneManager.LoadScene("DetailScene");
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
            
            var bundleData = _bundleViews[view];
            if (!bundleData.CanPurchase()) yield break;
            bundleData.Purchase();
            
            CheckBuyViews();
        }

        private void CheckBuyViews()
        {
            foreach (var bundleView in _bundleViews.Keys)
            {
                bundleView.EnableBuyButton(_bundleViews[bundleView].CanPurchase());
            }
        }
    }
}