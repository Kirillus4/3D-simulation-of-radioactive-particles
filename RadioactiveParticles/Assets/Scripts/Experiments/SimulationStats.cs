using UnityEngine;
using UnityEngine.UI;
using System;
using System.Diagnostics;

public interface ILabStatistics
{
    int LivingParticles { get; }
    int EquipmentCount { get; }
}

public class SimulationStats : MonoBehaviour
{
    [SerializeField] private Text output;

    private ILabStatistics lab;
    private Process process;
    private double previousCpu;
    private double startTime;
    private int frames;
    private readonly FrameTiming[] timings = new FrameTiming[1];
    private double gpuTotal;
    private int gpuSamples;
    private readonly GpuUsage gpuUsage = new GpuUsage();

    private void Start()
    {
        lab = FindFirstObjectByType<LabExperiments>();
    }

    private void OnEnable()
    {
        startTime = Time.realtimeSinceStartupAsDouble;
        gpuUsage.Open();
        frames = 0;
        gpuSamples = 0;
        gpuTotal = 0;
        try
        {
            process = Process.GetCurrentProcess();
            previousCpu = process.TotalProcessorTime.TotalSeconds;
        }
        catch (Exception)
        {
            CloseProcess();
        }
    }

    private void Update()
    {
        frames++;
        if (FrameTimingManager.IsFeatureEnabled())
        {
            FrameTimingManager.CaptureFrameTimings();
            if (FrameTimingManager.GetLatestTimings(1, timings) > 0 && timings[0].gpuFrameTime > 0)
            {
                gpuTotal += timings[0].gpuFrameTime;
                gpuSamples++;
            }
        }

        double now = Time.realtimeSinceStartupAsDouble;
        double elapsed = now - startTime;
        if (elapsed < 0.5)
            return;

        double fps = frames / elapsed;
        string gpu = "GPU: нет данных";
        if (gpuSamples > 0)
        {
            double ms = gpuTotal / gpuSamples;
            double percent = Math.Min(100, ms * fps / 10);
            gpu = $"GPU (доля кадра): {percent:0}% ({ms:0.0} мс)";
        }

        if (gpuUsage.TryRead(out uint gpuPercent))
            gpu = $"GPU (загрузка): {gpuPercent}%";

        output.text = $"FPS: {fps:0}\nCPU процесса: {ReadCpu(elapsed)}\n{gpu}\nЧастиц: {lab?.LivingParticles ?? 0}\nПредметов: {lab?.EquipmentCount ?? 0}";
        frames = 0;
        gpuTotal = 0;
        gpuSamples = 0;
        startTime = now;
    }

    private string ReadCpu(double elapsed)
    {
        if (process == null)
            return "нет данных";
        try
        {
            double cpu = process.TotalProcessorTime.TotalSeconds;
            double percent = (cpu - previousCpu) * 100 / (elapsed * Environment.ProcessorCount);
            previousCpu = cpu;
            return $"{Mathf.Clamp((float)percent, 0f, 100f):0.0}%";
        }
        catch (Exception)
        {
            CloseProcess();
            return "нет данных";
        }
    }

    private void OnDisable()
    {
        gpuUsage.Close();
        CloseProcess();
    }

    private void CloseProcess()
    {
        process?.Dispose();
        process = null;
    }
}
