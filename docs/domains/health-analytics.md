# Health Analytics

The business domain that combines personal data, nutrition and training into coherent trends,
balances and goal tracking.

**Status:** the bounded context is cut but not implemented. The service exists as a skeleton without
domain code, so everything below describes intent rather than shipped behavior.

## Purpose

[People](./people.md) knows who a person is and how their body and daily activity evolve,
[Nutrition](./nutrition.md) knows what was eaten, and [Fitness](./fitness.md) knows what was
trained. None of those contexts can answer a question that spans all three. Health Analytics exists
to combine those streams into clear, factual views that a person can understand and act on.

Health Analytics is **personal by default**: household membership never implicitly exposes one
person's analytics to another. Read-only access to another person's analytics is governed solely by
explicit data-sharing grants received from [People](./people.md).

Its presentation is calm and factual — showing measurements, balances, trends and progress against
a person's own goals rather than judging behavior or offering medical advice.

## Use cases

- View daily and period-based **energy balance**: energy intake from [Nutrition](./nutrition.md)
  compared against estimated baseline and everyday activity expenditure (derived from
  [People](./people.md)) plus active workout expenditure from [Fitness](./fitness.md).
- Track **nutrient and macronutrient trends** across days, weeks and months.
- Correlate **body measurements** (weight and height over time) with nutrition and training
  history.
- Define personal **health goals** (such as target weight, daily energy intake or macronutrient
  targets), track progress against them, and review how and why those goals evolved over time.
- Review **periodic summaries** (such as weekly or monthly overviews).
- View another person's analytics read-only when explicitly granted access via
  [People](./people.md), and **export or share** reports (exact formats and mechanisms to be
  defined).
- Later: surface AI-assisted narrative insights and pattern analyses across nutrition, training and
  body trends.

## Core concepts

### Daily summary

A per-person, per-day derived view maintained from incoming integration events. It brings together
recorded energy and nutrient intake, estimated resting and everyday activity expenditure, active
workout expenditure, training activity and the resulting energy balance. Retroactive corrections
arriving from People, Nutrition or Fitness update the affected day idempotently.

A day is the **local calendar day** each fact carries from the context that recorded it, never one
Health Analytics derives from an instant. Weekly overviews begin on the first day of the week the
person set in [People](./people.md). See [Patterns](../patterns.md#time-and-calendar-days).

### Health goal

An optional, user-owned aggregate representing a personal target — such as a target weight, daily
calorie target or macronutrient distribution.

A health goal is not just a current target number: it preserves **how the goal changed over time
and why** (created, adjusted with a reason, paused, achieved or retired), so a person can always
understand the story behind their targets alongside their historical trends.

### Trend and report

Multi-day, weekly or monthly views that place dimensions from different domains side by side — for
example body weight alongside average energy balance, or training volume alongside protein intake.
Reports also form the foundation for future export and sharing capabilities.

### Honest handling of missing data

Body data in [People](./people.md) is optional, and users do not log every single day. Health
Analytics never fabricates missing inputs:

- When physiological baseline attributes or daily activity level are missing, baseline energy
  expenditure is left unavailable rather than guessed. For now, it is calculated for adults only and
  stays unavailable for a person under 18.
- Days without confirmed consumption in [Nutrition](./nutrition.md) never count as zero calories
  eaten, so weekly and monthly averages reflect only days with recorded intake.

### Shared access

Read-only visibility into another person's analytics. Health Analytics does not own sharing rules
itself; it consumes explicit sharing grants and revocations published by [People](./people.md) and
enforces them locally without synchronous cross-service calls.

## Data sourcing

This is the defining constraint of the context and it is not negotiable: Health Analytics **never
reads another context's database and never calls another service synchronously**. Everything it
knows about people, food and training arrives as integration events from [People](./people.md),
[Nutrition](./nutrition.md) and [Fitness](./fitness.md), and it maintains its own models from them.
See [Patterns](../patterns.md).

That makes it a pure downstream consumer today — it publishes nothing that the other contexts need
— and the context whose consumer idempotency rules matter most in practice.

## Persistence strategy

**Not yet decided.** Following the per-aggregate rule in [Patterns](../patterns.md):

- **State-stored candidates:** daily summaries, cached upstream projections and shared-access
  records fed by foreign integration events, updated idempotently.
- **Event-sourced candidate:** **health goals**, because preserving the full sequence of goal
  changes together with the reasons behind each adjustment has genuine business and analytical
  value.

## Integration events

None yet.

- **Consumed candidates:**
  - From [People](./people.md): profile baseline attributes (date of birth, biological sex), body
    weight, height, daily activity level time series including removed values, the first day of
    the week, data-sharing
    grants/revocations, and the removal of a person, which erases everything held about them.
  - From [Nutrition](./nutrition.md): recorded, corrected and deleted consumption carrying its
    nutritional values, and meal slots explicitly marked as nothing eaten.
  - From [Fitness](./fitness.md): completed, corrected and deleted workout sessions with timing,
    duration, activity summary and active energy expenditure.
- **Published candidates:** none expected initially.

## Open questions

- Which concrete export formats (such as CSV, PDF or shareable snapshots) and report-sharing flows
  should be supported?
- How should later AI-assisted narrative insights work while staying factual, transparent and
  strictly non-medical?
- Which formulas should estimate resting metabolic rate and daily non-exercise activity expenditure
  from [People](./people.md) data, and how clearly should estimated figures be distinguished from
  recorded or measured inputs?
- How does a day without recorded intake become distinguishable from a day on which nothing was
  eaten, given what [Nutrition](./nutrition.md) publishes?
- How does active workout expenditure from [Fitness](./fitness.md) combine with baseline and
  everyday activity expenditure without counting resting expenditure twice?
- Where do the nutrient trends here end and the nutrient intake calculated in
  [Nutrition](./nutrition.md) begin?
- Should Health Analytics remain a pure downstream consumer permanently, or will any derived
  insight ever need to be published back to other contexts?
- Is Health Analytics one context long term, or will reporting and export eventually separate from
  analysis?
