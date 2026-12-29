using UnityEngine;

public abstract class CharacterStateMachine : StateMachine
{
    protected StateMachineManager stateMachineManager;
    public Characters characters { get; }
    private Animator animator;

    public CharacterReuseableData characterReuseableData { get; protected set; }

    public override void Update()
    {
        if (characterReuseableData != null)
            characterReuseableData.Update();

        stateMachineManager.Update();
    }

    public bool IsInState<T>()
    {
        return stateMachineManager.IsInState<T>();
    }
    public override void FixedUpdate()
    {
        base.FixedUpdate();
        stateMachineManager.FixedUpdate();
    }

    public override void LateUpdate()
    {
        base.LateUpdate();
        stateMachineManager.LateUpdate();
    }

    public override void OnEnable()
    {
        base.OnEnable();
        stateMachineManager.OnEnable();
        stateMachineManager.ResetState();
    }

    public override void OnDisable()
    {
        base.OnDisable();
        stateMachineManager.OnDisable();

        if (characterReuseableData != null)
            characterReuseableData.ResetData();
    }

    public virtual void OnAnimationTransition()
    {
        stateMachineManager.OnAnimationTransition();
    }

    public virtual void OnCollisionEnter(Collision collision)
    {
        stateMachineManager.OnCollisionEnter(collision);
    }

    public virtual void OnCollisionExit(Collision collision)
    {
        stateMachineManager.OnCollisionExit(collision);
    }

    public virtual void OnCollisionStay(Collision collision)
    {
        stateMachineManager.OnCollisionStay(collision);
    }
    public virtual void OnTriggerEnter(Collider Collider)
    {
        stateMachineManager.OnTriggerEnter(Collider);
    }

    public virtual void OnTriggerExit(Collider Collider)
    {
        stateMachineManager.OnTriggerExit(Collider);
    }

    public virtual void OnTriggerStay(Collider Collider)
    {
        stateMachineManager.OnTriggerStay(Collider);
    }

    public void ChangeState(IState newState)
    {
        stateMachineManager.ChangeState(newState);
    }
    protected void StartState(IState newState)
    {
        stateMachineManager.StartState(newState);
    }

    public CharacterStateMachine(Characters Character)
    {
        stateMachineManager = new StateMachineManager();
        characters = Character;
        animator = characters.Animator;
        InitComponent();
    }

    protected virtual void InitComponent()
    {

    }

    public override void OnDestroy()
    {
        base.OnDestroy();
        if (characterReuseableData != null)
            characterReuseableData.OnDestroy();
    }

    public void SetAnimationTrigger(string parameter)
    {
        if (animator == null)
            return;

        animator.ResetTrigger(parameter);
        animator.SetTrigger(parameter);
    }

    public void StartAnimation(string parameter)
    {
        if (animator == null)
            return;

        animator.SetBool(parameter, true);
    }

    public void StopAnimation(string parameter)
    {
        if (animator == null)
            return;

        animator.SetBool(parameter, false);
    }
}
