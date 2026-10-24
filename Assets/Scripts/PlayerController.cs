using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{

    public Vector2Int Cell => m_CellPosition;

    private BoardManager m_Board;

    private Vector2Int m_CellPosition;
    private Animator m_Animator;

    [SerializeField] private InputActionReference moveAction;

    public float MoveSpeed = 5f;

    private bool hasMoved;
    private bool m_IsGameOver;
    private bool m_IsMoving;
    private Vector3 m_MoveTarget;

    private void Awake()
    {
        m_Animator = GetComponent<Animator>();
    }

    private void OnEnable()
    {
        moveAction.action.Enable();
        hasMoved = false;
    }

    private void OnDisable()
    {
        moveAction.action.Disable();
    }

    public void Init()
    {
        m_IsGameOver = false;
        m_IsMoving = false;
        hasMoved = false;

        m_Animator.SetBool("Moving", false);
    }

    public void Spawn(BoardManager boardManager, Vector2Int cell)
    {
        m_Board = boardManager;

        // Place the player immediately at the starting cell.
        MoveTo(cell, true);
    }

    public void MoveTo(Vector2Int cell, bool immediate = false)
    {
        m_CellPosition = cell;
        m_MoveTarget = m_Board.CellToWorld(cell);

        if (immediate)
        {
            m_IsMoving = false;
            transform.position = m_MoveTarget;
        }
        else
        {
            m_IsMoving = true;
        }

        m_Animator.SetBool("Moving", m_IsMoving);
    }

    public void GameOver()
    {
        m_IsGameOver = true;
        m_IsMoving = false;

        m_Animator.SetBool("Moving", false);
    }

    private void Update()
    {
        
        if (m_IsGameOver)
        {
            if (Keyboard.current.enterKey.wasPressedThisFrame)
            {
                GameManager.Instance.StartNewGame();
            }

            return;
        }

        Vector2 input = moveAction.action.ReadValue<Vector2>();

        // Remember when the controls are released.
        if (input.magnitude < 0.1f)
        {
            hasMoved = false;
        }

        // Finish the current movement before accepting another move.
        if (m_IsMoving)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                m_MoveTarget,
                MoveSpeed * Time.deltaTime
            );

            if (transform.position == m_MoveTarget)
            {
                m_IsMoving = false;
                m_Animator.SetBool("Moving", false);

                BoardManager.CellData arrivedCell =
                    m_Board.GetCellData(m_CellPosition);

                if (arrivedCell != null &&
                    arrivedCell.ContainedObject != null)
                {
                    arrivedCell.ContainedObject.PlayerEntered();
                }
            }

            return;
        }

        if (input.magnitude < 0.1f)
        {
            return;
        }

        if (hasMoved)
        {
            return;
        }

        hasMoved = true;

        Vector2Int newCellTarget = m_CellPosition;

        if (input.y > 0)
        {
            newCellTarget.y += 1;
        }
        else if (input.y < 0)
        {
            newCellTarget.y -= 1;
        }
        else if (input.x > 0)
        {
            newCellTarget.x += 1;
        }
        else if (input.x < 0)
        {
            newCellTarget.x -= 1;
        }

        BoardManager.CellData cellData =
            m_Board.GetCellData(newCellTarget);

        if (cellData != null && cellData.Passable)
        {
            GameManager.Instance.TurnManager.Tick();

            // Food may have reached zero during this turn.
            if (m_IsGameOver)
            {
                return;
            }

            if (cellData.ContainedObject == null)
            {
                MoveTo(newCellTarget);
            }
            else if (cellData.ContainedObject.PlayerWantsToEnter())
            {
                MoveTo(newCellTarget);
            }
        }
    }
}