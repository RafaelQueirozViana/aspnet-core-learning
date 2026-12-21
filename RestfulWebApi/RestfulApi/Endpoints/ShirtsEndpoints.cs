public static class ShirtsEndpoints
{
    private readonly static List<ShirtsResponse> shirtsList = [];
    public static void CreateShirtEndpoints(this WebApplication app)
    {
        const string specificIdRouteName = "findByIdRoute";
        var group = app.MapGroup("/shirts");
        
        group.MapGet("/", () => shirtsList);

        group.MapGet("/{id}", (int id) =>
        {
           int index = shirtsList.FindIndex(shirt => shirt.Id == id);
           if(index == -1)
            {
                return Results.NotFound();
            }
            return Results.Ok(shirtsList[index]);
        }).WithName(specificIdRouteName);

        group.MapPost("/", (ShirtsRequest shirtRequest) =>
        {
            ShirtsResponse shirtToAdd = new ShirtsResponse(shirtsList.Count + 1, shirtRequest.Name, shirtRequest.Price);
            shirtsList.Add(shirtToAdd);
            return Results.CreatedAtRoute(specificIdRouteName, new {id = shirtToAdd.Id}, shirtToAdd);
        });

        group.MapPut("/{id}", (int id, ShirtsUpdate shirtUpdateRequest) =>
        {
            int index = shirtsList.FindIndex(shirt => shirt.Id == id);
            if(index == -1)
            {
                return Results.NotFound();
            }
            ShirtsResponse shirtToUpdate = new ShirtsResponse(id, shirtUpdateRequest.Name, shirtUpdateRequest.Price);

            shirtsList[index] = shirtToUpdate;
            return Results.Ok(shirtToUpdate);
        });
    }
}