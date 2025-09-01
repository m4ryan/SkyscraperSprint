using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;

public class PlayerHitResponder : MonoBehaviour
{
    public event Action OnPlayerHit;
    public void TakeHit()
    {
        OnPlayerHit?.Invoke();
        // TODO: apply time/health penalty, i-frames, knockback, etc.
    }
}
