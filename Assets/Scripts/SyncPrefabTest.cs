using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using HoloToolkit.Sharing;
using HoloToolkit.Sharing.Spawning;
using HoloToolkit.Unity;

public class SyncPrefabTest : MonoBehaviour {

	// Use this for initialization
	void Start () {
        this.MakeModelPartMoveableAndTrackable(this.transform.gameObject, 0, true);

        // And all of its children are also moveable.
        var childCount = this.transform.childCount;

        // NB: 1 to N because the have the model in slot 0.
        for (int i = 1; i <= childCount; i++)
        {
            // NB: We add 1 because the model itself is in slot 1.
            var child = this.transform.GetChild(i - 1);
            this.MakeModelPartMoveableAndTrackable(child.gameObject, i, true);
        }
    }

    SyncSpawnedObject MakeModelPartMoveableAndTrackable(GameObject objectInstance, int indexIntoRootSyncStore, bool isExporter)
    {
        SyncSpawnedObject dataModel = null;

        if (isExporter)
        {
            dataModel = new SyncSpawnedObject();
            dataModel.GameObject = objectInstance; ;
            dataModel.Initialize(objectInstance.name, objectInstance.transform.GetFullPath());
            dataModel.Transform.Position.Value = objectInstance.transform.localPosition;
            dataModel.Transform.Rotation.Value = objectInstance.transform.localRotation;
            dataModel.Transform.Scale.Value = objectInstance.transform.localScale;

            SharingStage.Instance.Root.ModelObjects.AddObject(dataModel);
        }
        else
        {
            dataModel =
              SharingStage.Instance.Root.ModelObjects.GetDataArray()[indexIntoRootSyncStore];
        }
        var synchronizer = objectInstance.EnsureComponent<TransformSynchronizer>();
        synchronizer.TransformDataModel = dataModel.Transform;

        return (dataModel);
    }


    // Update is called once per frame
    void Update () {
		
	}
}
