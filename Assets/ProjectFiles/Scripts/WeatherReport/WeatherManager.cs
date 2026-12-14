
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class WeatherManager : MonoBehaviour
{
    [Header("OpenWeatherMap")]
    [SerializeField] private string apiKey = "YOUR_API_KEY";

    [Header("Settings")]
    [SerializeField] private bool fetchOnStart = true;
    [SerializeField] private bool useCelsius = true;

    public WeatherResponse CurrentWeather { get; private set; }
    public LocationResponse CurrentLocation { get; private set; }

    public event Action<LocationResponse> OnLocationReceived;
    public event Action<WeatherResponse> OnWeatherReceived;
    public event Action<string> OnError;

    private const string LOCATION_API =
    "https://ipwho.is/";

    private const string WEATHER_API =
        "https://api.openweathermap.org/data/2.5/weather";

    private void Start()
    {
        if (fetchOnStart)
            GetCurrentWeather();
    }

    public void GetCurrentWeather()
    {
        if (string.IsNullOrWhiteSpace(apiKey) ||
            apiKey == "YOUR_API_KEY")
        {
            ReportError("OpenWeatherMap API key is missing.");
            return;
        }

        StartCoroutine(GetLocationRoutine());
    }

    // STEP 1: Get approximate location using IP


    private IEnumerator GetLocationRoutine()
    {
        using (UnityWebRequest request =
               UnityWebRequest.Get(LOCATION_API))
        {
            request.timeout = 20;

            yield return request.SendWebRequest();

            Debug.Log("Location HTTP Status: " + request.responseCode);
            Debug.Log("Location Response: " +
                      request.downloadHandler.text);

            if (request.result != UnityWebRequest.Result.Success)
            {
                ReportError(
                    "Location API Error: " +
                    request.responseCode + " - " +
                    request.error
                );

                yield break;
            }

            LocationApiResponse response =
                JsonUtility.FromJson<LocationApiResponse>(
                    request.downloadHandler.text
                );

            if (response == null || !response.success)
            {
                ReportError(
                    response != null
                        ? response.message
                        : "Invalid location response"
                );

                yield break;
            }

            CurrentLocation = new LocationResponse
            {
                city = response.city,
                region = response.region,
                country = response.country,
                latitude = response.latitude,
                longitude = response.longitude,
                accuracyRadius = 0
            };

            Debug.Log("City: " + response.city);
            Debug.Log("Latitude: " + response.latitude);
            Debug.Log("Longitude: " + response.longitude);

            OnLocationReceived?.Invoke(CurrentLocation);

            yield return GetWeatherRoutine(
                response.latitude,
                response.longitude
            );

            //yield return GetWeatherRoutine(30.7046, 76.7179);
        }
    }



    // STEP 2: Get current weather
    private IEnumerator GetWeatherRoutine(
        double latitude,
        double longitude)
    {
        string units = useCelsius ? "metric" : "imperial";

        string url =
            WEATHER_API +
            $"?lat={latitude.ToString(System.Globalization.CultureInfo.InvariantCulture)}" +
            $"&lon={longitude.ToString(System.Globalization.CultureInfo.InvariantCulture)}" +
            $"&appid={UnityWebRequest.EscapeURL(apiKey)}" +
            $"&units={units}";

        using (UnityWebRequest request =
               UnityWebRequest.Get(url))
        {
            request.timeout = 20;

            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                ReportError(
                    "Weather API Error: " + request.error +
                    "\n" + request.downloadHandler.text
                );

                yield break;
            }

            try
            {
                WeatherResponse response =
                    JsonUtility.FromJson<WeatherResponse>(
                        request.downloadHandler.text
                    );

                if (response == null ||
                    response.weather == null ||
                    response.weather.Length == 0)
                {
                    ReportError("Invalid weather data received.");
                    yield break;
                }

                CurrentWeather = response;

                Debug.Log("Weather data received successfully!");
                Debug.Log($"City: {response.name}");
                Debug.Log($"Temperature: {response.main.temp}°");
                Debug.Log($"Condition: {response.weather[0].description}");
                Debug.Log($"Humidity: {response.main.humidity}%");
                Debug.Log($"Wind Speed: {response.wind.speed}");

                OnWeatherReceived?.Invoke(CurrentWeather);
            }
            catch (Exception e)
            {
                ReportError("Weather JSON Error: " + e.Message);
            }
        }
    }

    private void ReportError(string message)
    {
        Debug.LogError(message);
        OnError?.Invoke(message);
    }
}

// -----------------------------
// IP LOCATION API DATA CLASSES
// -----------------------------

//[Serializable]
//public class LocationApiResponse
//{
//    public bool success;
//    public LocationApiData data;
//}

[Serializable]
public class LocationApiData
{
    public GeoLocation geoLocation;
}

[Serializable]
public class GeoLocation
{
    public string city;
    public string region;
    public string country;

    public double latitude;
    public double longitude;
    public float accuracy_radius;
}

// -----------------------------
// LOCATION DATA
// -----------------------------

[Serializable]
public class LocationResponse
{
    public string city;
    public string region;
    public string country;

    public double latitude;
    public double longitude;

    public float accuracyRadius;
}



[Serializable]
public class LocationApiResponse
{
    public bool success;
    public string city;
    public string region;
    public string country;
    public double latitude;
    public double longitude;
    public string message;
}



// -----------------------------
// WEATHER API DATA CLASSES
// -----------------------------

[Serializable]
public class WeatherResponse
{
    public CoordinateData coord;
    public WeatherCondition[] weather;
    public MainWeatherData main;
    public WindData wind;
    public CloudData clouds;
    public SystemData sys;

    public int visibility;
    public long dt;
    public int timezone;
    public string name;
}

[Serializable]
public class CoordinateData
{
    public double lon;
    public double lat;
}

[Serializable]
public class WeatherCondition
{
    public int id;
    public string main;
    public string description;
    public string icon;
}

[Serializable]
public class MainWeatherData
{
    public float temp;
    public float feels_like;
    public float temp_min;
    public float temp_max;
    public int pressure;
    public int humidity;
}

[Serializable]
public class WindData
{
    public float speed;
    public float deg;
    public float gust;
}

[Serializable]
public class CloudData
{
    public int all;
}

[Serializable]
public class SystemData
{
    public string country;
    public long sunrise;
    public long sunset;
}
