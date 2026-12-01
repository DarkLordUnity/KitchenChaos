using UnityEngine;

public class SelectedCounterVisual : MonoBehaviour
{
    [SerializeField] private ClearCounter clearCounter;
    [SerializeField] private GameObject visualGameObject;

    private void Start()
    {
        Player.Instance.OnSelectedCounterChanged += Player_OnSelectedCounterChanged;
    }

    private void Player_OnSelectedCounterChanged(object sender, Player.OnSelectedCounterChangedEventArgs e)
    {
        if (e.selectedCounter == clearCounter) // selectedCounter - стойка, которую игрок сейчас выбрал. Она пришла через событие из Player. clearCounter — стойка, к которой прикреплён этот скрипт SelectedCounterVisual. Она назначается через Inspector. Тут сравнивают стойку, которую выбрал игрок, с той стойкой, к которой прикреплён этот скрипт. Если они совпадают, то показываем визуализацию выбранной стойки, если нет — скрываем её
        {
            Show();
        }
        else
        {
            Hide();
        }
    }

    private void Show()
    {
        visualGameObject.SetActive(true);
    }

    private void Hide()
    {
        visualGameObject.SetActive(false);
    }
}
