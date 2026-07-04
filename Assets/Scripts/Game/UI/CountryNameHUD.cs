using TMPro;
using UnityEngine;
using GeoGame.Localization;

public class CountryNameHUD : MonoBehaviour
{
	public int maxCountryNameLength = 22;
	public float updateInterval = 0.15f;

	[Header("References")]
	public Player player;
	public WorldLookup worldLookup;
	public CountryData countryData;
	public TMP_Text countryNameText;

	int currentCountryIndex = int.MinValue;
	float timeSinceLastUpdate;

	void OnEnable()
	{
		LocalizationManager.onLanguageChanged += OnLanguageChanged;
	}

	void OnDisable()
	{
		LocalizationManager.onLanguageChanged -= OnLanguageChanged;
	}

	void OnLanguageChanged()
	{
		if (currentCountryIndex >= 0)
		{
			UpdateDisplayText(currentCountryIndex);
		}
	}

	void Update()
	{
		if (!GameController.IsState(GameState.Playing))
		{
			if (currentCountryIndex != int.MinValue)
			{
				currentCountryIndex = int.MinValue;
				countryNameText.text = string.Empty;
			}
			return;
		}

		timeSinceLastUpdate += Time.deltaTime;
		if (timeSinceLastUpdate < updateInterval)
		{
			return;
		}
		timeSinceLastUpdate = 0;

		Coordinate coordinate = GeoMaths.PointToCoordinate(player.transform.position.normalized);
		TerrainInfo terrainInfo = worldLookup.GetTerrainInfoImmediate(coordinate);
		int countryIndex = terrainInfo.inOcean ? -1 : terrainInfo.countryIndex;

		if (countryIndex == currentCountryIndex)
		{
			return;
		}

		currentCountryIndex = countryIndex;
		if (countryIndex < 0)
		{
			countryNameText.text = string.Empty;
		}
		else
		{
			UpdateDisplayText(countryIndex);
		}
	}

	void UpdateDisplayText(int countryIndex)
	{
		Country country = countryData.Countries[countryIndex];
		string countryName = LocalizationManager.Localize($"countryCode3.{country.alpha3Code}");
		if (countryName.Length > maxCountryNameLength)
		{
			countryName = country.abbreviation;
		}
		countryNameText.text = countryName;
	}
}
