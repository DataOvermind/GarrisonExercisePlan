

public abstract class TowerBaseState 
{
    protected Tower currentTower;
    public abstract void OnEnter(Tower tower);

    public abstract void LogicUpdate();
    public abstract void PhysicsUpdate();

    public abstract void OnExit();
}