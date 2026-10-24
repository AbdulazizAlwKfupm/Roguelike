using UnityEngine;

public class Enemy : CellObject
{
    public int Health = 3;

    private int m_CurrentHealth;
    private TurnManager m_TurnManager;

    public override void Init(Vector2Int coord)
    {
        base.Init(coord);
        m_CurrentHealth = Health;

        m_TurnManager = GameManager.Instance.TurnManager;
        m_TurnManager.OnTick += TurnHappened;
    }

    private void OnDestroy()
    {
        if (m_TurnManager != null)
        {
            m_TurnManager.OnTick -= TurnHappened;
        }
    }

    public override bool PlayerWantsToEnter()
    {
        m_CurrentHealth -= 1;

        if (m_CurrentHealth <= 0)
        {
            var cell = GameManager.Instance.BoardManager.GetCellData(m_Cell);
            cell.ContainedObject = null;
            Destroy(gameObject);
        }

        return false;
    }

    private bool MoveTo(Vector2Int coord)
    {
        var board = GameManager.Instance.BoardManager;
        var targetCell = board.GetCellData(coord);

        // Never enter the player's cell.
        if (coord == GameManager.Instance.PlayerController.Cell)
        {
            return false;
        }

        // Only enter empty, passable cells.
        if (targetCell == null ||
            !targetCell.Passable ||
            targetCell.ContainedObject != null)
        {
            return false;
        }

        var currentCell = board.GetCellData(m_Cell);
        currentCell.ContainedObject = null;

        targetCell.ContainedObject = this;
        m_Cell = coord;
        transform.position = board.CellToWorld(coord);

        return true;
    }

    private void TurnHappened()
    {
        var playerCell = GameManager.Instance.PlayerController.Cell;

        int xDist = playerCell.x - m_Cell.x;
        int yDist = playerCell.y - m_Cell.y;

        int absXDist = Mathf.Abs(xDist);
        int absYDist = Mathf.Abs(yDist);

        // Attack when directly beside the player.
        if ((xDist == 0 && absYDist == 1) ||
            (yDist == 0 && absXDist == 1))
        {
            GameManager.Instance.ChangeFood(-3);
        }
        else if (absXDist > absYDist)
        {
            if (!TryMoveInX(xDist))
            {
                TryMoveInY(yDist);
            }
        }
        else
        {
            if (!TryMoveInY(yDist))
            {
                TryMoveInX(xDist);
            }
        }
    }

    private bool TryMoveInX(int xDist)
    {
        if (xDist == 0)
        {
            return false;
        }

        if (xDist > 0)
        {
            return MoveTo(m_Cell + Vector2Int.right);
        }

        return MoveTo(m_Cell + Vector2Int.left);
    }

    private bool TryMoveInY(int yDist)
    {
        if (yDist == 0)
        {
            return false;
        }

        if (yDist > 0)
        {
            return MoveTo(m_Cell + Vector2Int.up);
        }

        return MoveTo(m_Cell + Vector2Int.down);
    }
}