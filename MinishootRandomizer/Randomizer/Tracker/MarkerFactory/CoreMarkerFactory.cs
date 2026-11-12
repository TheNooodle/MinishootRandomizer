using System;
using System.Collections.Generic;
using UnityEngine;

namespace MinishootRandomizer;

public class CoreMarkerFactory : IMarkerFactory
{
    private readonly IObjectFinder _objectFinder;
    private readonly ILocationRepository _locationRepository;
    private readonly IEventRepository _eventRepository;
    private readonly ILogger _logger = new NullLogger();

    private GameObject _markerParent;
    private GameObject _markerPrefab = null;

    public CoreMarkerFactory(IObjectFinder objectFinder, ILocationRepository locationRepository, IEventRepository eventRepository, ILogger logger = null)
    {
        _objectFinder = objectFinder;
        _locationRepository = locationRepository;
        _eventRepository = eventRepository;
        _logger = logger ?? new NullLogger();
    }

    public List<GameObject> CreateMarkerObjects(TrackerMap map)
    {
        List<GameObject> markers = new List<GameObject>();
        foreach (MarkerData markerData in map.MarkerDatas)
        {
            markers.AddRange(CreateMarkerObjects(map, markerData));
        }

        return markers;
    }

    public List<GameObject> CreateMarkerObjects(TrackerMap map, MarkerData markerData)
    {
        if (_markerParent == null)
        {
            _markerParent = _objectFinder.FindObject(new ByName("Collectable (Overworld)"));
        }
        if (_markerParent == null)
        {
            _logger.LogError("Could not find MapMarkers object");
            return new List<GameObject>();
        }

        return CreateMarkers(markerData, map);
    }

    private List<GameObject> CreateMarkers(MarkerData markerData, TrackerMap map)
    {
        if (_markerPrefab == null)
        {
            _markerPrefab = CreatePrefab();
            if (_markerPrefab == null)
            {
                return new List<GameObject>();
            }
        }

        List<Location> locations = new List<Location>();
        foreach (string locationName in markerData.LocationNames)
        {
            Location location = _locationRepository.Get(locationName);
            if (location == null)
            {
                _logger.LogError($"Location {locationName} not found while creating marker");
                continue;
            }
            locations.Add(location);
        }

        NpcMarkerData npcMarkerData = markerData.NpcMarkerData;
        ScarabMarkerData scarabMarkerData = markerData.ScarabMarkerData;
        SpiritMarkerData spiritMarkerData = markerData.SpiritMarkerData;
        ObjectiveMarkerData objectiveMarkerData = markerData.ObjectiveMarkerData;
        EventMarkerData eventMarkerData = markerData.EventMarkerData;

        List<GameObject> markers = new List<GameObject>();
        for (int i = 0; i < markerData.Coordinates.Count; i++)
        {
            Tuple<float, float> coordinate = markerData.Coordinates[i];
            GameObject markerObject = GameObject.Instantiate(_markerPrefab);
            markerObject.name = $"{map.Identifier} {markerData}_{i}";
            _logger.LogDebug($"Instantiating tracker marker {markerObject.name}");
            markerObject.transform.SetParent(_markerParent.transform);
            markerObject.transform.position = new Vector3(coordinate.Item1, coordinate.Item2, 90f);
            markerObject.transform.localScale = new Vector3(0.18f, 0.18f, 0.18f);

            if (markerObject.GetComponent<ForceDeactivationComponent>())
            {
                GameObject.Destroy(markerObject.GetComponent<ForceDeactivationComponent>());
            }
            if (markerObject.GetComponent<MapMarkerView>())
            {
                GameObject.Destroy(markerObject.GetComponent<MapMarkerView>());
            }

            GameObject spriteObject = markerObject.transform.Find("Image").gameObject;
            FloatyAnimationComponent animationComponent = markerObject.AddComponent<FloatyAnimationComponent>();
            animationComponent.SetSpeed(3.0f);
            RandomizerTrackerMarkerComponent markerComponent = markerObject.AddComponent<RandomizerTrackerMarkerComponent>();
            markerComponent.SetSpriteObject(spriteObject);
            markerComponent.SetMap(map);
            markerComponent.SetLocations(locations);

            if (locations.Count > 0)
            {
                LocationMarker locationMarker = new LocationMarker(locations);
                OolLocationMarker oolLocationMarker = new OolLocationMarker(locations);
                markerComponent.AddMarker(locationMarker);
                markerComponent.AddMarker(oolLocationMarker);
            }

            if (npcMarkerData != null)
            {
                Location npcLocation = _locationRepository.Get(npcMarkerData.LocationName);
                if (npcLocation == null)
                {
                    _logger.LogError($"Location {npcMarkerData.LocationName} not found while creating marker");
                }
                else
                {
                    NpcMarker npcMarker = new NpcMarker(npcLocation, npcMarkerData.NpcIdentifier);
                    OolNpcMarker oolNpcMarker = new OolNpcMarker(npcLocation, npcMarkerData.NpcIdentifier);
                    markerComponent.AddMarker(npcMarker);
                    markerComponent.AddMarker(oolNpcMarker);
                }
            }

            if (scarabMarkerData != null)
            {
                Dictionary<string, Location> scarabLocations = new Dictionary<string, Location>();
                foreach (KeyValuePair<string, string> scarabLocationPair in scarabMarkerData.ScarabLocationMap)
                {
                    Location scarabLocation = _locationRepository.Get(scarabLocationPair.Value);
                    if (scarabLocation == null)
                    {
                        _logger.LogError($"Location {scarabLocationPair.Value} not found while creating marker");
                    }
                    else
                    {
                        scarabLocations.Add(scarabLocationPair.Key, scarabLocation);
                    }
                }

                ScarabMarker scarabMarker = new ScarabMarker(scarabLocations);
                OolScarabMarker oolScarabMarker = new OolScarabMarker(scarabLocations);
                markerComponent.AddMarker(scarabMarker);
                markerComponent.AddMarker(oolScarabMarker);
            }

            if (spiritMarkerData != null)
            {
                Location spiritLocation = _locationRepository.Get(spiritMarkerData.LocationName);
                if (spiritLocation == null)
                {
                    _logger.LogError($"Location {spiritMarkerData.LocationName} not found while creating marker");
                }
                else
                {
                    SpiritMarker spiritMarker = new SpiritMarker(spiritLocation, spiritMarkerData.SpiritIdentifier);
                    OolSpiritMarker oolSpiritMarker = new OolSpiritMarker(spiritLocation, spiritMarkerData.SpiritIdentifier);
                    markerComponent.AddMarker(spiritMarker);
                    markerComponent.AddMarker(oolSpiritMarker);
                }
            }

            if (objectiveMarkerData != null)
            {
                if (objectiveMarkerData.ObjectiveEventIdentifier != null)
                {
                    Event objectiveEvent = _eventRepository.Get(objectiveMarkerData.ObjectiveEventIdentifier);
                    ObjectiveMarker objectiveEventMarker = new ObjectiveMarker(objectiveEvent, objectiveMarkerData.ObjectiveGoal);
                    OolObjectiveMarker oolObjectiveEventMarker = new OolObjectiveMarker(objectiveEvent, objectiveMarkerData.ObjectiveGoal);
                    markerComponent.AddMarker(objectiveEventMarker);
                    markerComponent.AddMarker(oolObjectiveEventMarker);
                }
                else
                {
                    Location objectiveLocation = _locationRepository.Get(objectiveMarkerData.ObjectiveLocationIdentifier);
                    if (objectiveLocation == null)
                    {
                        _logger.LogError($"Location {objectiveMarkerData.ObjectiveLocationIdentifier} not found while creating marker");
                    }
                    else
                    {
                        ObjectiveMarker objectiveMarker = new ObjectiveMarker(objectiveLocation, objectiveMarkerData.ObjectiveGoal);
                        OolObjectiveMarker oolObjectiveMarker = new OolObjectiveMarker(objectiveLocation, objectiveMarkerData.ObjectiveGoal);
                        markerComponent.AddMarker(objectiveMarker);
                        markerComponent.AddMarker(oolObjectiveMarker);
                    }
                }
            }

            if (eventMarkerData != null)
            {
                Event markerEvent = _eventRepository.Get(eventMarkerData.EventIdentifier);
                EventMarker eventMarker = new EventMarker(markerEvent);
                OolEventMarker oolEventMarker = new OolEventMarker(markerEvent);
                markerComponent.AddMarker(eventMarker);
                markerComponent.AddMarker(oolEventMarker);
            }

            markerObject.SetActive(true);

            markers.Add(markerObject);
        }

        return markers;
    }

    private GameObject CreatePrefab()
    {
        GameObject prefabOrigin = _objectFinder.FindObject(new ByName("MapMarkerCollectableOverworld(Clone)"));
        if (prefabOrigin == null)
        {
            _logger.LogError("Could not find MapMarkerCollectableOverworld(Clone) object");
            return null;
        }

        _markerPrefab = GameObject.Instantiate(prefabOrigin);
        _logger.LogDebug("Instantiating tracker marker prefab from template MapMarkerCollectableOverworld(Clone)");

        return _markerPrefab;
    }
}
