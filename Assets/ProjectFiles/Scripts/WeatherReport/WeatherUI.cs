
using TMPro;
using UnityEngine;

public class WeatherUI : MonoBehaviour
{
    [SerializeField] private WeatherManager weatherManager;

    [Space]
    [SerializeField] TextMeshProUGUI cityName;
    [SerializeField] TextMeshProUGUI temp;
    [SerializeField] TextMeshProUGUI humidity;
    [SerializeField] TextMeshProUGUI wind;
    [SerializeField] TextMeshProUGUI clouds;
    [SerializeField] TextMeshProUGUI visibility;

    private void OnEnable()
    {
        weatherManager.OnWeatherReceived += HandleWeather;
        weatherManager.OnError += HandleError;
    }

    private void OnDisable()
    {
        weatherManager.OnWeatherReceived -= HandleWeather;
        weatherManager.OnError -= HandleError;
    }

    private void HandleWeather(WeatherResponse weather)
    {
        cityName.text = "City: " + weather.name;

        temp.text = "Temperature: " + weather.main.temp + "°C";

        Debug.Log("Feels Like: " + weather.main.feels_like + "°C");

        humidity.text = "Humidity: " + weather.main.humidity + "%";

        Debug.Log("Weather: " + weather.weather[0].description);

        wind.text = "Wind: " + weather.wind.speed + " m/s";

        clouds.text = "Clouds: " + weather.clouds.all + "%";

        visibility.text = "Visibility: " + weather.visibility + " meters";
    }

    private void HandleError(string error)
    {
        Debug.LogError(error);
    }
}
