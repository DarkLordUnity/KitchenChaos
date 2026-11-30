using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 7f;

    [SerializeField] private GameInput gameInput; //Ссылка на скрипт GameInput, чтобы получить доступ к переменной inputVector, тут можно было ничего не писать, а в Awake() написать  .GetComponent<GameInput>(), но так будет лучше, так как мы можем перетащить ссылку в инспекторе, а не искать компонент в коде

    [SerializeField] private LayerMask countersLayerMask; //Лекция 13. Слой, на котором находятся объекты, с которыми персонаж может взаимодействовать, чтобы мы могли использовать его в методе HandleInteractions()
    private bool isWalking; //Переменная Анимации для отслеживания состояния движения персонажа

    private Vector3 lastInteractDir; //Лекция 13. Переменная для хранения последнего направления движения персонажа, чтобы мы могли использовать его для взаимодействия с объектами, даже если персонаж стоит на месте

    private ClearCounter selectedCounter; //Лекция 15. Переменная для хранения ссылки на объект ClearCounter, с которым персонаж может взаимодействовать, чтобы мы могли использовать его в методе HandleInteractions()   

    private void Start() //Лекция 14. Подписываемся на событие OnInteractAction, чтобы мы могли реагировать на нажатие кнопки взаимодействия
    {
        gameInput.OnInteractAction += GameInput_OnInteractAction; //Лекция 14. Подписываемся на событие OnInteractAction, чтобы мы могли реагировать на нажатие кнопки взаимодействия
    }

    private void GameInput_OnInteractAction(object sender, System.EventArgs e)
    {
        if (selectedCounter != null) //Лекция 15. Проверяем, есть ли у персонажа объект ClearCounter, с которым он может взаимодействовать, чтобы мы могли использовать его в методе HandleInteractions()
        {
            selectedCounter.Interact(); //Лекция 15. Вызываем метод Interact() у объекта ClearCounter, с которым персонаж может взаимodействовать, чтобы мы могли использовать его в методе HandleInteractions()
        }


    }

    private void Update()
    {
        HandleMovement(); //Метод для обработки движения персонажа, который будет вызываться каждый кадр
        HandleInteractions(); //Метод для обработки взаимодействий с объектами, который будет вызываться каждый кадр

    }

    public bool IsWalking()
    {
        return isWalking; //Метод для получения значения переменной isWalking, чтобы другие скрипты могли узнать, движется ли персонаж
    }

    private void HandleInteractions()
    {
        Vector2 inputVector = gameInput.GetMovementVectorNormalized();

        Vector3 moveDir = new Vector3(inputVector.x, 0f, inputVector.y);

        if (moveDir != Vector3.zero)
        {
            lastInteractDir = moveDir; //Лекция 13. Если персонаж движется, то мы обновляем переменную lastInteractDir, чтобы мы могли использовать ее для взаимодействия с объектами, даже если персонаж стоит на месте
        }

        float interactDistance = 2f;
        if (Physics.Raycast(transform.position, lastInteractDir, out RaycastHit raycastHit, interactDistance, countersLayerMask)) //RaycastHit - это структура, которая хранит информацию о том, что было поражено лучом, в данном случае мы используем его для того, чтобы узнать, что находится перед персонажем на расстоянии interactDistance
        {
            if (raycastHit.transform.TryGetComponent(out ClearCounter clearCounter)) //Проверяем, есть ли у объекта, в который попал луч, компонент ClearCounter, если есть, то мы можем взаимодействовать с ним 
            {
                if (clearCounter != selectedCounter)//Лекция 15. Если объект, в который попал луч, отличается от объекта, с которым персонаж может взаимодействовать, то мы обновляем переменную selectedCounter, мы делаем это для того, чтобы мы могли взаимодействовать с новым объектом, даже если персонаж стоит на месте. Проверяет, выбрана ли уже эта стойка. Если нет — она становится новой выбранной стойкой. clearCounter — стойка, которую сейчас обнаружил Raycast. selectedCounter - стойка выбранная раньше. Если они разные, значит мы нашли новую стойку и делаем ее выбранной. Если они одинаковые, значит мы уже выбрали эту стойку и ничего не делаем.
                {
                    selectedCounter = clearCounter; //Делаем стойку выбранной
                }
            }
            else //Если у объекта, в который попал луч, нет компонента ClearCounter, то мы обнуляем переменную selectedCounter
            {
                selectedCounter = null;
            }
        }
        else //Если луч не попал ни в один объект, то мы обнуляем переменную selectedCounter
        {
            selectedCounter = null;
        }

        Debug.Log(selectedCounter);
    }



    private void HandleMovement()
    {
        Vector2 inputVector = gameInput.GetMovementVectorNormalized();//Получаем данные, вектор движения из скрипта GameInput 

        Vector3 moveDir = new Vector3(inputVector.x, 0f, inputVector.y);

        float playerRadius = 0.7f; //Размер персонажа, чтобы персонаж не проходил сквозь стены, так как у нас нет коллайдера на персонаже, а есть только коллайдер на стенах, поэтому мы проверяем, есть ли препятствие перед персонажем, если есть, то персонаж не будет двигаться в этом направлении
        float playerHeight = 2f; //Высота персонажа, чтобы персонаж не проходил сквозь стены, так как у нас нет коллайдера на персонаже, а есть только коллайдер на стенах, поэтому мы проверяем, есть ли препятствие перед персонажем, если есть, то персонаж не будет двигаться в этом направлении
        float moveDistance = moveSpeed * Time.deltaTime; //Шаг, на который персонаж будет двигаться в этом кадре, чтобы персонаж не проходил сквозь стены, так как у нас нет коллайдера на персонаже, а есть только коллайдер на стенах, поэтому мы проверяем, есть ли препятствие перед персонажем, если есть, то персонаж не будет двигаться в этом направлении
        bool canMove = !Physics.CapsuleCast(transform.position, transform.position + Vector3.up * playerHeight, playerRadius, moveDir, moveDistance); //Проверяем, есть ли препятствие перед персонажем !true, если есть, то персонаж не будет двигаться в этом направлении, так как получим false

        // If we cannot move in the desired direction, attempt to move only along the X or Z axis
        if (!canMove)
        {
            // Cannot move towards moveDir

            // Attempt only X movement
            Vector3 moveDirX = new Vector3(moveDir.x, 0, 0).normalized;
            canMove = !Physics.CapsuleCast(transform.position, transform.position + Vector3.up * playerHeight, playerRadius, moveDirX, moveDistance);

            if (canMove)
            {
                // Can move only on the X
                moveDir = moveDirX;
            }
            else
            {
                // Cannot move only on the X

                // Attempt only Z movement
                Vector3 moveDirZ = new Vector3(0, 0, moveDir.z).normalized;
                canMove = !Physics.CapsuleCast(transform.position, transform.position + Vector3.up * playerHeight, playerRadius, moveDirZ, moveDistance);

                if (canMove)
                {
                    // Can move only on the Z
                    moveDir = moveDirZ;
                }
                else
                {
                    // Cannot move in any direction
                }
            }
        }



        if (canMove) //Если есть препятствие перед персонажем, то персонаж не будет двигаться в этом направлении, а если нет препятствия, то персонаж будет двигаться в этом направлении
        {
            transform.position += moveDir * moveDistance;
        }

        isWalking = moveDir != Vector3.zero; //Анимация ходьбы будет проигрываться только когда персонаж движется

        float rotateSpeed = 10f;

        if (moveDir != Vector3.zero) //Если персонаж движется, то мы будем поворачивать его в направлении движения, чтобы он смотрел в сторону движения
        {
            transform.forward = Vector3.Slerp(transform.forward, moveDir, Time.deltaTime * rotateSpeed);

        }
    }
}
