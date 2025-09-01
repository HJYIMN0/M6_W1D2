using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Esercizio01 : MonoBehaviour
{
    ParticleSystem _pl;

    private int index = 0;

    private void Awake()
    {
        _pl = GetComponent<ParticleSystem>();
        if (_pl == null)
        {
            Debug.LogError("ParticleSystem component not found!");
            return;
        }

        _pl.Play();
    }

    private void Update()
    {

        #region singlebuttons
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            Mode01();
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            Mode02();
        }
        else if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            Mode03();
        }
        #endregion

        #region switchcases

        if (Input.GetButtonDown("Jump"))
        {
            index = (index + 1) % 3;
            switch (index)
            {
                case 0:
                    Mode01();
                    break;
                case 1:
                    Mode02();
                    break;
                case 2:
                    Mode03();
                    break;
            }
        }

        #endregion

    }

    #region Modes
    public void Mode01()
    {
        _pl.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        ParticleSystem.MainModule main = _pl.main;

        main.duration = 5f;
        main.startLifetime = 1f;
        main.startSpeed = 1f;
        main.startSize = 0.1f;
        main.startColor = Color.red;
        main.loop = true;

        _pl.Play();
    }

    public void Mode02()
    {
        _pl.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        ParticleSystem.MainModule main = _pl.main;
        main.duration = 3f;
        main.startLifetime = 2f;
        main.startSpeed = 2f;
        main.startSize = 0.2f;
        main.startColor = Color.green;
        main.loop = true;
        _pl.Play();
    }

    public void Mode03()
    {
        _pl.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        ParticleSystem.MainModule main = _pl.main;

        main.duration = 1f;
        main.startLifetime = 0.5f;
        main.startSpeed = 3f;
        main.startSize = 0.3f;
        main.startColor = Color.blue;
        main.loop = true;
        _pl.Play();
    }

    #endregion
}


