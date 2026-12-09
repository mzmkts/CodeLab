using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CommandProcessor : MonoBehaviour
{
    public static CommandProcessor Instance { get; private set; }

    private struct GameCommand
    {
        public Action action;
        public bool waitForPhysics;

        public GameCommand(Action action, bool waitForPhysics)
        {
            this.action = action;
            this.waitForPhysics = waitForPhysics;
        }
    }

    private readonly Queue<GameCommand> queue = new Queue<GameCommand>();

    private bool isProcessing;

    public bool IsBusy => isProcessing || queue.Count > 0;

    public event Action OnQueueFinished;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void Enqueue(Action action, bool waitForPhysics = false)
    {
        if (action == null)
            return;

        queue.Enqueue(new GameCommand(action, waitForPhysics));

        if (!isProcessing)
            StartCoroutine(ProcessQueue());
    }

    private IEnumerator ProcessQueue()
    {
        isProcessing = true;

        while (queue.Count > 0)
        {
            GameCommand command = queue.Dequeue();

            try
            {
                command.action.Invoke();
            }
            catch (Exception e)
            {
                Debug.LogError("Command error: " + e);
                queue.Clear();
                break;
            }

            if (command.waitForPhysics)
            {
                Physics.SyncTransforms();

                yield return new WaitForFixedUpdate();
            }
        }

        isProcessing = false;

        OnQueueFinished?.Invoke();
    }

    public void ClearQueue()
    {
        queue.Clear();
    }
}
