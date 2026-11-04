using System;
using UnityEngine;

namespace _1_Scripts.Infrastructure.Logic
{
  public class UniqueId : MonoBehaviour
  {
    public string Id;

    public void GenerateId() => 
      Id = $"{gameObject.scene.name}_{Guid.NewGuid().ToString()}";
  }
}