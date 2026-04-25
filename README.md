# MyApp - Blazor WebAssembly Chart Application

## Description
A Blazor WebAssembly application for data visualization using Chart.js.

## Features

### 1. My Chart Page (/myChart)
- Add data points with label and value
- Data displayed in a table with remove option
- Chart updates dynamically when data is added or removed
- Chart type can be changed: bar, line, pie
- Right-click on chart to change colors
- Clear Data button removes all data

### 2. Function Chart Page (/functionChart)
- Select a mathematical function: y = a*x, y = a*x+b, sin(x), cos(x), log(x), x²
- Define X range (start, end) and step value
- Chart generated based on selected function

### 3. API Chart Page (/apiChart)
- Fetches real weather data from Open-Meteo REST API (free, no API key)
- Select city: Gdańsk, Warsaw, London, Berlin, Paris
- Select variable: temperature, precipitation, wind speed
- Data displayed in table and bar chart

## Technologies
- .NET 10 Blazor WebAssembly
- Chart.js
- Bootstrap 5
- Open-Meteo API

## How to Run
dotnet run
Open browser at `http://localhost:5069`
