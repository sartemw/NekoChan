using System.Collections;
using UnityEngine;

namespace _1_Scripts.Infrastructure
{
  public interface ICoroutineRunner
  {
    Coroutine StartCoroutine(IEnumerator coroutine);
  }
}