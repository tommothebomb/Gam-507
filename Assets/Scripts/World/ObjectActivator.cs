using UnityEngine;

public class ObjectActivator : MonoBehaviour
{
    Animator anim;
    public string parameter;
    public parameterType paramType;
    public bool boolSet = true;
    public int intSet = 0;
    public float floatSet = 0f;
    public enum parameterType
    {
        _trigger,
        _bool,
        _float,
        _int,
    }
    public enum materialType{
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
    public void Activate( )
    {
        Debug.Log("test, remove later.");
        switch (paramType)
        {
            case parameterType._trigger:
                anim.SetTrigger(parameter);
                break;
            case parameterType._bool:
                anim.SetBool(parameter, boolSet);
                break;
            case parameterType._float:
                anim.SetFloat(parameter, floatSet);
                break;
            case parameterType._int:
                anim.SetInteger(parameter, intSet);
                break;
        }
    }
}
