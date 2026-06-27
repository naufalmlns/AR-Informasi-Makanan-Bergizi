using UnityEngine;

public class ComboMarkerTrigger : MonoBehaviour {
    public int markerID; 

    public void OnMarkerFound() {
        // --- LOG PELACAK ---
        Debug.Log("Vuforia melihat marker ID: " + markerID); 

        if (ARComboManager.instance != null) {
            ARComboManager.instance.TambahMarker(markerID);
        } else {
            Debug.LogError("Gawat! ARComboManager tidak ditemukan di Scene!");
        }
    }

    public void OnMarkerLost() {
        Debug.Log("Marker ID: " + markerID + " hilang dari layar.");
        
        if (ARComboManager.instance != null) {
            ARComboManager.instance.HapusMarker(markerID);
        }
    }
}