using Infrastructure.Logic;
using UnityEngine;
using UnityEngine.UI;

namespace Infrastructure.UI.Elements
{
  public class ActorUI : MonoBehaviour
  {
    public HpBar HpBar;
    private IHealth _health;

    public void Construct(IHealth health)
    {
      _health = health;
      _health.HealthChanged += UpdateHpBar;
    }

    private void Start()
    {
      IHealth health = GetComponent<IHealth>();
      
      if(health != null)
        Construct(health);
    }

    private void OnDestroy()
    {
      if (_health != null)
        _health.HealthChanged -= UpdateHpBar;
    }

    private void UpdateHpBar()
    {
      HpBar.SetValue(_health.Current, _health.Max);
    }

    public void TestButtonClick()
    {
      _health.TakeDamage(1);
    }
  }
}