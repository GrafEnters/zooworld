using UnityEngine;
using UnityEngine.AddressableAssets;
using ZooWorld.Core.FoodChain;

namespace ZooWorld.Gameplay.Configs {
    [CreateAssetMenu(menuName = "Zoo World/Animal", fileName = "Animal")]
    public sealed class AnimalConfig : ScriptableObject, IAnimalConfig {
        [SerializeField] private bool _isEnabled = true;
        [SerializeField] private FoodChainRole _role;
        [SerializeField] private AssetReferenceGameObject _body;
        [SerializeField] private MovementConfig _movement;

        public bool IsEnabled => _isEnabled;
        public FoodChainRole Role => _role;
        public string BodyKey => _body.AssetGUID;
        public IMovementConfig Movement => _movement;
    }
}
