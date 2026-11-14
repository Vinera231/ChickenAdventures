using UnityEngine;

public class PickEgg : MonoBehaviour
{
    [SerializeField] private GameObject _eggInBirdNet;
    [SerializeField] private GameObject _lastEggInBirdNet;

    public void Pick()
    {
        _eggInBirdNet.SetActive(true);
        _lastEggInBirdNet.SetActive(false);
    }
}