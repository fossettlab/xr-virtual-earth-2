using System.Collections;
using UnityEngine;
using System.IO;
using UnityEngine.Networking;
using System.Collections.Generic;

namespace TriLib
{
	namespace Samples
	{
		/// <summary>
		/// Represents a model downloader sample class.
		/// </summary>
		public class ModelDownloader : MonoBehaviour
		{
            public GameObject parentObject;
            public GameObject stageObject;
            public string ModelName;
            public int numberOfTextureFiles;
            public Vector3 FBXPosition;
            public Vector3 FBXRotation;
            public float FBXScale;

            /// <summary>
            /// Replace this constant value with your model URI.
            /// </summary>
            //private const string ModelURI = "https://github.com/assimp/assimp/blob/master/test/models/FBX/spider.fbx?raw=true";

            //private const string ModelURI = "https://langsdorf.blob.core.windows.net/paramaribo/Galena.dae";
            //private const string TextureURI = "http://epsc.wustl.edu/~martinpratt/AssetBundles/BasaltColumns.png";
            /// <summary>
            /// Replace this constant value with the local path you want your model to be saved.
            /// </summary>
            //private const string ModelLocalPath = "/spider.fbx";
            private const string ModelLocalPath = "/apollo17.x3d";

            /// <summary>
            /// Change this constant value to change your model scale.
            /// </summary>
            private const float ModelScale = 1f;

			/// <summary>
			/// <see cref="UnityEngine.Networking.UnityWebRequest"/> instance used to download the model.
			/// </summary>
			private UnityWebRequest _unityWebRequest;
            //private UnityWebRequest _unityWebRequest2;

            /// <summary>
            /// <see cref="UnityEngine.GUIStyle"/> instance used to center the GUI text.
            /// </summary>
            private GUIStyle _centeredStyle;

			/// <summary>
			/// <see cref="UnityEngine.Rect"/> instance used to display the centered text.
			/// </summary>
			private Rect _centeredRect;

			/// <summary>
			/// Starts downloading the model and setups the centered rect.
			/// </summary>
			protected void Start()
			{
				StartCoroutine(DownloadModel());
				_centeredRect = new Rect(Screen.width / 2 - 100, Screen.height / 2 - 25, 200, 50);
			}

			/// <summary>
			/// Shows the download progress.
			/// </summary>
			protected void OnGUI()
			{
				if (_unityWebRequest == null || _unityWebRequest.isDone)
				{
					return;
				}
				if (_centeredStyle == null)
				{
					_centeredStyle = GUI.skin.GetStyle("Label");
					_centeredStyle.alignment = TextAnchor.UpperCenter;
				}
				GUI.Label(_centeredRect, string.Format("Downloaded {0:P2}", _unityWebRequest.downloadProgress), _centeredStyle);
			}

           
            /// <summary>
            /// Downloads the model.
            /// </summary>
            /// <returns>Coroutine <see cref="System.Collections.IEnumerator"/></returns>
            private IEnumerator DownloadModel()
			{
                string ModelURI = "http://martinpratt@epsc.wustl.edu/~martinpratt/AssetBundles/" + ModelName + ".x3d";

                GameObject nparentObject = Instantiate(parentObject);
                nparentObject.name = ModelName;
                nparentObject.transform.parent = stageObject.transform;
                _unityWebRequest = UnityWebRequest.Get(ModelURI);
                // _unityWebRequest2 = UnityWebRequest.Get(TextureURI);
				yield return _unityWebRequest.Send();
				if (string.IsNullOrEmpty(_unityWebRequest.error))
				{
					using (var assetLoader = new AssetLoader())
					{
						var assetLoaderOptions = AssetLoaderOptions.CreateInstance();
						assetLoaderOptions.Scale = ModelScale;
                        assetLoaderOptions.DontLoadCameras = true;
                        assetLoaderOptions.DontLoadLights = true;
                        assetLoaderOptions.GenerateMeshColliders = true;
						assetLoader.LoadFromMemory(_unityWebRequest.downloadHandler.data, ModelLocalPath, assetLoaderOptions, nparentObject);
					}
				}
				_unityWebRequest.Dispose();
				_unityWebRequest = null;

                /*//Add the texture file: this only works for 1 texture file at the moment. If that's all it can do I'll have to go and reprocess 8K textures for all models
                Renderer[] rends = nparentObject.GetComponentsInChildren<Renderer>();
                Texture2D tex;
                tex = new Texture2D(4, 4, TextureFormat.DXT1, false);

                string textureURL = "http://martinpratt@epsc.wustl.edu/~martinpratt/AssetBundles/" + ModelName + ".png"; 

                foreach (var rend in rends)
                {
                    using (WWW www = new WWW(textureURL))
                    {
                        yield return www;
                        www.LoadImageIntoTexture(tex);
                        rend.material = new Material(Shader.Find("Unlit/Texture"));
                        rend.material.SetTexture("_MainTex", tex);
                    }

                }
                */
                //apply necessary transformations
                nparentObject.transform.position = FBXPosition;
                nparentObject.transform.eulerAngles = FBXRotation;
                nparentObject.transform.localScale = Vector3.one * FBXScale;
            }
		}
	}
}