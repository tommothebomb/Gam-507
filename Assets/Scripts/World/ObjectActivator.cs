using UnityEditor;
using UnityEngine;

public class ObjectActivator : MonoBehaviour
{
    Animator anim;
    //[ConditionalField(nameof(spawnMethod), false,SpawningMethod.Delay)]
    public bool ignoreActivation = false;
    public GameObject activatableObject;
    [Header("Activation Settings")]
    public string parameter;
    public parameterType paramType;
    public bool boolSet = true;
    public int intSet = 0;
    public float floatSet = 0f;

    [Header("Audio Settings")]
    public string eventID;
    public string[] eventID2;
    bool playedEvent = false;

    public enum parameterType
    {
        _trigger,
        _bool,
        _float,
        _int,
        _null
    }
    public enum materialType
    {
        wood,
        metal,
        plastic,
        glass,
        fabric
    }
    private void Awake()
    {
        if (gameObject.TryGetComponent<Animator>(out Animator anim1))
        {
            anim = anim1;
        }
        else if (transform.parent.TryGetComponent<Animator>(out Animator anim2))
        {
            anim = anim2;
        }
        else if (transform.parent.parent.TryGetComponent<Animator>(out Animator anim3))
        {
            anim = anim3;
        }
        else
        {
            Debug.LogWarning("Cant find animator on object, parent or grandparent of: " + gameObject.name +
                " please fix your heirarchy, even just three checks is too much.");
        }
    }

    public void SelfAnimate() //DO NOT USE FOR FUNCTIONS IN SCRIPTS. THIS IS ONLY FOR ANIMATIONS.
    {
        if (eventID != string.Empty || eventID != null)
        AkUnitySoundEngine.PostEvent(eventID, gameObject);
        switch (paramType)
        {
            case parameterType._trigger:
                anim.SetTrigger(parameter);
                ActivateOther();
                break;
            case parameterType._bool:
                anim.SetBool(parameter, boolSet);
                ActivateOther();
                break;
            case parameterType._float:
                anim.SetFloat(parameter, floatSet);
                ActivateOther();
                break;
            case parameterType._int:
                anim.SetInteger(parameter, intSet);
                ActivateOther();
                break;
            case parameterType._null:
                return;
        }
    }

    public void PlayAltSound(int num)
    {
        AkUnitySoundEngine.PostEvent(eventID2[num], gameObject);
    }
    public void Activate()
    {
        if (ignoreActivation)
        return;
        if (eventID != string.Empty || eventID != null)
        AkUnitySoundEngine.PostEvent(eventID, gameObject);
        switch (paramType)
        {
            case parameterType._trigger:
                anim.SetTrigger(parameter);
                ActivateOther();
                break;
            case parameterType._bool:
                anim.SetBool(parameter, boolSet);
                ActivateOther();
                break;
            case parameterType._float:
                anim.SetFloat(parameter, floatSet);
                ActivateOther();
                break;
            case parameterType._int:
                anim.SetInteger(parameter, intSet);
                ActivateOther();
                break;
            case parameterType._null:
                return;
        }
    }
    public void ActivateOther()
    {
        if (activatableObject != null)
            activatableObject.GetComponent<ObjectActivator>().Activate();
        else return;
    }
}
