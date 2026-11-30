using System;
using System.Threading.Tasks;
using RadTadDev.Logger;
using UnityEngine.SceneManagement;

namespace RadTadDev.SceneSystem
{
    /// <summary>
    /// A scene manager that uses Unity's scene loading directly.
    /// </summary>
    public class UnitySceneManager : ISceneManager
    {
        /// <inheritdoc />
        public async Task<Scene> LoadAsync(SceneReference scene, LoadSceneMode mode = LoadSceneMode.Additive)
        {
            await SceneManager.LoadSceneAsync(scene, mode).AsTaskAsync();
            return SceneManager.GetSceneByName(scene.Name);
        }

        /// <inheritdoc />
        public Task UnloadAsync(SceneReference scene)
        {
			try
			{
                var operation = SceneManager.UnloadSceneAsync(scene);

                if (operation == null)
                {
                    throw new InvalidOperationException($"Failed to unload scene {scene}. IsValid = {SceneManager.GetSceneByName(scene).IsValid()}");
                }

                return operation.AsTaskAsync();
			}
            catch
			{
				Log.Error($"Failed to unload scene {scene}");
				throw;
			}
        }

        /// <inheritdoc />
        public Task OnInstalledAsync(Scene scene)
        {
            return Task.CompletedTask;
        }

        /// <inheritdoc />
        public Task OnUninstalledAsync(Scene scene)
        {
            return Task.CompletedTask;
        }
    }
}
