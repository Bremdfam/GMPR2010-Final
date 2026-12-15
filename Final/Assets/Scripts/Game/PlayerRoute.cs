using System.Collections.Generic;
using UnityEngine;

/*
 * PROVIDED FILE
 *
 * Stores one player's token, destination, current path, and display colour.
 */
[System.Serializable]
public class PlayerRoute
{
    [SerializeField]
    private string playerName = "Player";
    [SerializeField]
    private TokenController token;
    [SerializeField]
    private HexCell goalCell;
    [SerializeField]
    private Color pathColour = Color.white;

    private List<HexNode> currentPath = new List<HexNode>();

    public string PlayerName { get { return playerName; } }
    public TokenController Token { get { return token; } }
    public HexCell GoalCell { get { return goalCell; } }
    public Color PathColour { get { return pathColour; } }
    public List<HexNode> CurrentPath { get { return currentPath; } set { currentPath = value; } }
    public bool HasReachedGoal { get { return token != null && token.CurrentCell == goalCell; } }
}
