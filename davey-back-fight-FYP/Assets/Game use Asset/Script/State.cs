
public abstract class State 
{

    // gameobject when first time enter the scene Enter() function is called first 

    public abstract void Enter();

    // update loop will run every fram 

    public abstract void Tick(float deltaTime);


    // gameobject when remove from scene 
    public abstract void Exit();



   
}
