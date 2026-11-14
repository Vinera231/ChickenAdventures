using UnityEngine;

public class Egg : MonoBehaviour
{
    [SerializeField] private int _amount;
    [SerializeField] private PickEgg _eggCollected;
    [SerializeField] private CollectEggs _panelWin;
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out Player player))
        {
            player.CollectCoin(_amount);
            gameObject.SetActive(false);
            _eggCollected.Pick();
            SfXPlayer.Instance.PlayPickEgg();
            _panelWin.AddEgg();
        }
    }
}
