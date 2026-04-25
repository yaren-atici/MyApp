@using MyApp.Models
@inject Services.ChartDataService ChartService

<div class="card">
    <div class="card-header">
        <h3>Add Value</h3>
    </div>
    <div class="card-body">
        <EditForm Model="newPoint" OnValidSubmit="HandleValidSubmit">
            <DataAnnotationsValidator/>
            <div class="form-control m-2">
                <label>Label:</label>
                <InputText @bind-Value="newPoint.Label" class="form-control" />
            </div>
            <div class="form-control m-2">
                <label>Value:</label>
                <InputNumber @bind-Value="newPoint.Value" class="form-control" />
            </div>
            <button type="submit" class="btn btn-secondary">Add</button>
        </EditForm>
    </div>
    <hr>
    <table class="table table-striped">
        <thead>
            <tr>
                <th>Label</th>
                <th>Value</th>
                <th>Actions</th>
            </tr>
        </thead>
        <tbody>
            @foreach (var point in ChartService.GetDataPoints())
            {
                <tr>
                    <td>@point.Label</td>
                    <td>@point.Value</td>
                    <td>
                        <button class="btn btn-danger btn-sm" @onclick="() => RemovePoint(point)">Remove</button>
                    </td>
                </tr>
            }
        </tbody>
    </table>
</div>

@code {
    private ChartDataPoint newPoint = new ChartDataPoint();

    void HandleValidSubmit()
    {
        ChartService.AddDataPoint(newPoint);
        newPoint = new ChartDataPoint();
    }

    void RemovePoint(ChartDataPoint point)
    {
        ChartService.RemoveDataPoint(point);
    }
}