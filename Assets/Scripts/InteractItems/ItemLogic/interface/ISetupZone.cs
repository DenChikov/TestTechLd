using UnityEngine;

public interface ISetupZone
{
    public void SetupZone(GameObject _gameObject, BoxCollider _box, Vector3 _interact)
    {
        
        _gameObject.layer = LayerMask.NameToLayer("Interact");
        _box.includeLayers = LayerMask.GetMask("Player");
        if (_box == null)
        {
            _box = _gameObject.AddComponent<BoxCollider>();
            _box.size = _interact;
            _box.isTrigger = true;
        }
        else
        {
            _box.size = _interact;
        }

    }
}
