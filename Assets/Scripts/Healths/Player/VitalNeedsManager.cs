using System.Collections;
using UnityEngine;

public class VitalNeedsManager : MonoBehaviour
{
    [SerializeField] protected PlayerHealth playerHealth;
    [SerializeField] protected float decrease;
    [SerializeField] protected float decreaseRate;
    [SerializeField] protected float maxPoints;
    [SerializeField] protected int damagePerSeconds;
    protected float points;
    protected Bar bar;

    private void Awake()
    {
        points = maxPoints;
    }
    protected virtual IEnumerator Start()
    {
        while (true)
        {
            if (points <= 0)
            {
                yield return null;
                continue;
            }

            float decreasePerSeconds = (decrease / decreaseRate) * Time.deltaTime;
            points -= decreasePerSeconds;

            if (points < 0)
            {
                points = 0;
                StartCoroutine(OnBarFinished());
            }

            UpdateBar();
            yield return null;

        }
    }
    protected IEnumerator OnBarFinished()
    {
        while (points <= 0)
        {
            playerHealth.Damage(damagePerSeconds);
            yield return new WaitForSeconds(1);
        }
    }

    public void AddPoints(float pts)
    {
        points += pts;

        if (points > maxPoints)
            points = maxPoints;

        UpdateBar();
    }

    protected void UpdateBar()
    {
        bar.UpdateBar(points / maxPoints);
    }
}
