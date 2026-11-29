using System;
using UnityEngine;

public class GameInput : MonoBehaviour
{
    private PlayerInputActions playerInputActions; //Пишем переменную playerInputActions, которая будет хранить объект PlayerInputActions, который был создан автоматически при создании Input Actions, когда поставили галочку Generate C# Class, чтобы мы могли использовать его в коде

    public event EventHandler OnInteractAction; //Лекция 14. Создаем событие OnInteractAction, которое будет вызываться, когда игрок нажимает кнопку взаимодействия "E", чтобы другие скрипты могли подписаться на это событие и выполнять свои действия
    private void Awake()
    {
        playerInputActions = new PlayerInputActions(); //Создаем объект PlayerInputActions, который был создан автоматически при создании Input Actions, когда поставили галочку Generate C# Class, чтобы мы могли использовать его в коде
        playerInputActions.Player.Enable(); //Включаем действия игрока, чтобы они могли быть использованы в коде
        playerInputActions.Player.Interact.performed += Interact_performed;
    }

    private void Interact_performed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        //Debug.Log(obj); //Выводим в консоль сообщение, что кнопка взаимодействия была нажата
        OnInteractAction?.Invoke(this, EventArgs.Empty); //Вызываем событие OnInteractAction, чтобы другие скрипты могли реагировать на нажатие кнопки взаимодействия
    }

    public Vector2 GetMovementVectorNormalized() //Для того, чтоб ыотдать данные скрипту Player, который будет использовать их для движения персонажа
    {
        Vector2 inputVector = playerInputActions.Player.Move.ReadValue<Vector2>(); //Получаем значение вектора движения из Input Actions, который был создан автоматически при создании Input Actions, когда поставили галочку Generate C# Class, чтобы мы могли использовать его в коде

        return inputVector.normalized;
    }
}
