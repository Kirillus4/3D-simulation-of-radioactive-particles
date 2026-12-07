using UnityEngine;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(-50)]
public class LabExperiments : MonoBehaviour, ILabStatistics
{
    public static readonly string[] ScenePaths =
    {
        "Assets/Scenes/SampleScene.unity",
        "Assets/Scenes/MirrorAndMagnets.unity",
        "Assets/Scenes/SecondaryEmission.unity"
    };

    [SerializeField] private GameObject experiment;
    [SerializeField] private int experimentIndex;
    [SerializeField] private GameObject[] equipment;

    public int Current => experimentIndex;
    public bool Paused { get; private set; }
    public float Speed { get; private set; } = 1f;
    public int Pending { get; set; } = -1;
    public Dosimeter[] Detectors { get; private set; }
    public DraggableObject PrimarySource { get; private set; }
    public RadiationActivator Rod { get; private set; }

    public int EquipmentCount { get; private set; }
    public int LivingParticles
    {
        get
        {
            int count = 0;
            if (ParticleSimulation.Instance)
            {
                foreach (ParticleData particle in ParticleSimulation.Instance.GetActiveParticles())
                {
                    if (particle && particle.IsAlive)
                        count++;
                }
            }
            return count;
        }
    }

    private bool loading;

    private void Awake()
    {
        Time.timeScale = 1f;
        EquipmentCount = experiment.GetComponentsInChildren<DraggableObject>().Length;
        Detectors = experiment.GetComponentsInChildren<Dosimeter>();
        Rod = experiment.GetComponentInChildren<RadiationActivator>();
        foreach (RadiationSource source in experiment.GetComponentsInChildren<RadiationSource>())
        {
            if (!source.GetComponent<RadiationActivator>())
            {
                PrimarySource = source.GetComponent<DraggableObject>();
                break;
            }
        }
    }

    public void Load(int index)
    {
        if (loading || index < 0 || index >= ScenePaths.Length)
            return;

        string path = ScenePaths[index];
        int buildIndex = SceneUtility.GetBuildIndexByScenePath(path);
        if (buildIndex < 0)
        {
            Debug.LogError("Сцена отсутствует в списке сборки: " + path, this);
            return;
        }

        loading = true;
        Time.timeScale = 1f;
        SceneManager.LoadScene(buildIndex, LoadSceneMode.Single);
    }

    public void TogglePause()
    {
        Paused = !Paused;
        Time.timeScale = Paused ? 0f : Speed;
    }

    public void SetSpeed(float value)
    {
        Speed = value;
        if (!Paused)
            Time.timeScale = Speed;
    }

    public DraggableObject Place(Vector3 position)
    {
        GameObject item = Instantiate(equipment[Pending], position, Quaternion.identity, experiment.transform);
        Pending = -1;
        EquipmentCount++;
        return item.GetComponent<DraggableObject>();
    }

    private void OnDestroy()
    {
        Time.timeScale = 1f;
    }
}
