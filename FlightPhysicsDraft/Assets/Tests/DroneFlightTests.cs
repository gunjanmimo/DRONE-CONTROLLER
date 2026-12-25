using System.Collections;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

/// <summary>Flies the drone in the real scene with scripted commands.</summary>
public class DroneFlightTests
{
    private class ScriptedInput : IDroneInput
    {
        public Vector2 Cyclic { get; set; }
        public float Pedals { get; set; }
        public float Throttle { get; set; }
    }

    const string scene = "Assets/Scenes/DroneFlight.unity";
    private Drone_Controller drone;
    private Drone_Wind wind;
    private Drone_Battery battery;
    private ScriptedInput input;
    private readonly InputTestFixture keys = new InputTestFixture();
    private Keyboard keyboard;

    private float Tilt { get => Vector3.Angle(drone.transform.up, Vector3.up); }
    private Vector3 Position { get => drone.transform.position; }

    [UnitySetUp]
    public IEnumerator LoadScene()
    {
        keys.Setup();
        keyboard = InputSystem.AddDevice<Keyboard>();
        yield return EditorSceneManager.LoadSceneAsyncInPlayMode(scene, new LoadSceneParameters(LoadSceneMode.Single));
        drone = Object.FindAnyObjectByType<Drone_Controller>();
        Assert.IsNotNull(drone, "The scene has no drone.");
        wind = drone.GetComponent<Drone_Wind>();
        battery = drone.GetComponent<Drone_Battery>();
        wind.SetWind(Vector3.zero, 0f);
        input = new ScriptedInput();
        drone.InputSource = input;
    }

    [UnityTearDown]
    public IEnumerator Unload()
    {
        Object.Destroy(drone.gameObject);
        yield return null;
        keys.TearDown();
    }

    private static IEnumerator Fly(float seconds)
    {
        float end = Time.fixedTime + seconds;
        while (Time.fixedTime < end) { yield return new WaitForFixedUpdate(); }
    }

    [UnityTest]
    public IEnumerator HoversInStillAir()
    {
        Vector3 start = Position;
        yield return Fly(5f);
        Debug.Log($"[flight] hover drift {(Position - start).magnitude:F3} m, tilt {Tilt:F2} deg, charge {battery.Charge:P1}");
        Assert.Less((Position - start).magnitude, 0.1f);
        Assert.Less(Tilt, 1f);
        Assert.Less(battery.Charge, 1f);
    }

    [UnityTest]
    public IEnumerator ClimbsThenHoldsHeight()
    {
        float start = Position.y;
        input.Throttle = 1f;
        yield return Fly(2f);
        input.Throttle = 0f;
        yield return Fly(3f);
        float held = Position.y;
        yield return Fly(2f);
        Debug.Log($"[flight] climbed {held - start:F2} m, then moved {Position.y - held:F3} m");
        Assert.Greater(held - start, 5f);
        Assert.AreEqual(held, Position.y, 0.2f);
    }

    [UnityTest]
    public IEnumerator PitchesForwardAndLevelsAgain()
    {
        input.Throttle = 1f;
        yield return Fly(3f);
        input.Throttle = 0f;
        yield return Fly(2f);
        Vector3 start = Position;
        Vector3 forward = drone.transform.forward;
        input.Cyclic = Vector2.up;
        yield return Fly(1.5f);
        float tilt = Tilt;
        Vector3 moved = Position - start;
        input.Cyclic = Vector2.zero;
        yield return Fly(1.5f);
        Debug.Log($"[flight] pitched to {tilt:F1} deg, moved {Vector3.Dot(moved, forward):F2} m forward, height change {moved.y:F2} m, levelled to {Tilt:F2} deg");
        Assert.AreEqual(30f, tilt, 3f);
        Assert.Greater(Vector3.Dot(moved, forward), 1f);
        Assert.AreEqual(0f, moved.y, 0.3f);
        Assert.Less(Tilt, 2f);
    }

    [UnityTest]
    public IEnumerator RollsRight()
    {
        input.Throttle = 1f;
        yield return Fly(3f);
        input.Throttle = 0f;
        Vector3 right = drone.transform.right;
        Vector3 start = Position;
        input.Cyclic = Vector2.right;
        yield return Fly(1f);
        Debug.Log($"[flight] rolled {Tilt:F1} deg, moved {Vector3.Dot(Position - start, right):F2} m right");
        Assert.Greater(Vector3.Dot(Position - start, right), 0.5f);
    }

    [UnityTest]
    public IEnumerator TurnsRightThenHoldsHeading()
    {
        float start = drone.transform.eulerAngles.y;
        input.Pedals = 1f;
        yield return Fly(1f);
        input.Pedals = 0f;
        yield return Fly(2f);
        float turned = Mathf.DeltaAngle(start, drone.transform.eulerAngles.y);
        yield return Fly(1f);
        float later = Mathf.DeltaAngle(start, drone.transform.eulerAngles.y);
        Debug.Log($"[flight] turned {turned:F1} deg, then {later - turned:F2} deg");
        Assert.Greater(turned, 60f);
        Assert.AreEqual(turned, later, 2f);
    }

    [UnityTest]
    public IEnumerator WindPushesTheDroneDownwind()
    {
        input.Throttle = 1f;
        yield return Fly(3f);
        input.Throttle = 0f;
        wind.SetWind(new Vector3(4f, 0f, 0f), 0f);
        Vector3 start = Position;
        yield return Fly(3f);
        Debug.Log($"[flight] wind moved the drone {Position.x - start.x:F2} m, tilt {Tilt:F2} deg");
        Assert.Greater(Position.x - start.x, 0.5f);
        Assert.Less(Tilt, 5f);
    }

    [UnityTest]
    public IEnumerator LandsWhenBatteryIsLow()
    {
        battery.SetCharge(0.05f);
        input.Throttle = 1f;
        float start = Position.y;
        yield return Fly(2f);
        Debug.Log($"[flight] low battery: height change {Position.y - start:F2} m");
        Assert.Less(Position.y, start - 0.5f);
    }

    [UnityTest]
    public IEnumerator StaysUprightWithEveryCommandAtFull()
    {
        input.Cyclic = Vector2.one;
        input.Pedals = 1f;
        input.Throttle = 1f;
        float worst = 0f;
        float end = Time.fixedTime + 6f;
        while (Time.fixedTime < end)
        {
            worst = Mathf.Max(worst, Tilt);
            yield return new WaitForFixedUpdate();
        }
        Debug.Log($"[flight] worst tilt {worst:F1} deg");
        Assert.Less(worst, 60f);
    }

    [UnityTest]
    public IEnumerator KeyboardReachesTheDrone()
    {
        Drone_Input keyInput = drone.GetComponent<Drone_Input>();
        keys.Press(keyboard.wKey);
        keys.Press(keyboard.upArrowKey);
        keys.Press(keyboard.rightArrowKey);
        yield return null;
        yield return null;
        Assert.AreEqual(1f, keyInput.Cyclic.y, 0.01f, "W");
        Assert.AreEqual(1f, keyInput.Throttle, 0.01f, "Up arrow");
        Assert.AreEqual(1f, keyInput.Pedals, 0.01f, "Right arrow");
        keys.Release(keyboard.wKey);
        yield return null;
        yield return null;
        Assert.AreEqual(0f, keyInput.Cyclic.y, 0.01f, "W released");
    }
}
