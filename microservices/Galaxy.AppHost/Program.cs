var builder = DistributedApplication.CreateBuilder(args);

var locationDatabase = builder.AddConnectionString("GalaxyLocation");
var bookingDatabase = builder.AddConnectionString("GalaxyBooking");
var showtimeDatabase = builder.AddConnectionString("GalaxyShowtime");
var customerDatabase = builder.AddConnectionString("GalaxyCustomer");
var bookingServiceBus = builder.AddAzureServiceBus("sbemulatorns")
    .RunAsEmulator(emulator => emulator.WithLifetime(ContainerLifetime.Persistent));
bookingServiceBus.AddServiceBusQueue("booking-checkout")
    .WithProperties(queue => queue.RequiresSession = true);
var paymentCapturedTopic = bookingServiceBus.AddServiceBusTopic("payment-captured");
paymentCapturedTopic.AddServiceBusSubscription("fulfilment");

var location = builder.AddProject<Projects.Galaxy_LocationApi>("location-api")
    .WithReference(locationDatabase, connectionName: "Galaxy")
    .WithUrlForEndpoint("http", url => url.Url = "/swagger");
var booking = builder.AddProject<Projects.Galaxy_BookingApi>("booking-api")
    .WithReference(bookingDatabase, connectionName: "Galaxy")
    .WithReference(bookingServiceBus)
    .WaitFor(bookingServiceBus)
    .WithUrlForEndpoint("http", url => url.Url = "/swagger");
var showtime = builder.AddProject<Projects.Galaxy_ShowtimeApi>("showtime-api")
    .WithReference(showtimeDatabase, connectionName: "Galaxy")
    .WithUrlForEndpoint("http", url => url.Url = "/swagger");
var fulfilment = builder.AddProject<Projects.Galaxy_FulfilmentApi>("fulfilment-api")
    .WithReference(customerDatabase, connectionName: "Galaxy")
    .WithReference(bookingServiceBus)
    .WaitFor(bookingServiceBus)
    .WithUrlForEndpoint("http", url => url.Url = "/swagger");

booking.WithEnvironment("Services__LocationApi", location.GetEndpoint("http"))
    .WithEnvironment("Services__ShowtimeApi", showtime.GetEndpoint("http"))
    .WithEnvironment("Services__FulfilmentApi", fulfilment.GetEndpoint("http"));

var frontend = builder.AddViteApp("frontend", "../../apps/frontend")
    .WithEnvironment("VITE_LOCATION_API_URL", location.GetEndpoint("http"))
    .WithEnvironment("VITE_BOOKING_API_URL", booking.GetEndpoint("http"))
    .WithEnvironment("VITE_SHOWTIME_API_URL", showtime.GetEndpoint("http"))
    .WithEnvironment("VITE_FULFILMENT_API_URL", fulfilment.GetEndpoint("http"))
    .WithExternalHttpEndpoints();

location.WithEnvironment("Cors__AllowedOrigins__0", frontend.GetEndpoint("http"));
booking.WithEnvironment("Cors__AllowedOrigins__0", frontend.GetEndpoint("http"));
showtime.WithEnvironment("Cors__AllowedOrigins__0", frontend.GetEndpoint("http"));
fulfilment.WithEnvironment("Cors__AllowedOrigins__0", frontend.GetEndpoint("http"));

builder.Build().Run();
