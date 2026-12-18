# Ad Slot Scheduler

A virtual broadcast day for scheduling campaigns across a limited number of channels. Change priorities and capacity, then replay publication and removal events without sending a message.

![Campaigns on two time lanes with priority controls and a virtual event log](docs/demo.png)

[Mobile preview](docs/mobile.png) · [C# source](src/) · [Tests](tests/) · [CI workflow](.github/workflows/test.yml)

## Run locally

Install the **.NET 10 SDK**. The browser UI uses plain HTML, CSS and JavaScript. No database, credentials or separate frontend build is required.

```sh
git clone https://github.com/rasam-sina/ad-slot-scheduler.git
cd ad-slot-scheduler
dotnet run --project src -- --urls http://127.0.0.1:5214
```

Open [the local demo](http://127.0.0.1:5214) in your browser. The app keeps no saved sessions.

## Try it

Start at 13:00 with two channels. Reduce capacity to one and inspect the waiting list. Raise **Transit** to priority five and watch the late slot move. Advance the clock to 20:00, then choose **Rewind** to replay the same plan.

## How it works

[Scheduler.cs](src/Scheduler.cs) places higher priorities first, preserving submission order for ties. For each campaign it searches forward from the earliest allowed start and selects the first free lane. Campaigns that cannot finish by 20:00 wait for capacity.

Intervals include the start and exclude the end. A placement ending at 12:00 releases its lane before a new one starts at 12:00.

[POST /schedule](src/Program.cs) rebuilds the plan and returns the event log through the requested hour. The view shows newest events first. Replaying a request produces the same event sequence without appending duplicates.

Tests check simultaneous boundaries, full-day lane occupancy, overflow, replay and duplicate campaign names.

## Run the tests

```sh
dotnet test tests --configuration Release
```

The xUnit suite uses synthetic inputs and runs without a server. The first restore downloads test packages from NuGet.

## Scope

This is a deterministic planning exercise with one-hour granularity. A priority-first greedy policy may leave capacity unused. It has no production queue, persistent job store, messaging credentials or live ad delivery.

## Usage

Published for portfolio review and local evaluation. See [LICENSE](LICENSE) for terms.
