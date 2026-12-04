# Fitness

The business domain concerned with physical activity and training.

**Status:** the bounded context is cut but not implemented. The service exists as a skeleton without
domain code, so everything below describes intent rather than shipped behavior.

## Purpose

A user manages the training side of their life here: which exercises exist and how to perform them
safely, how exercises combine into reusable workouts and training plans, what was actually trained,
how much active energy was spent, and how motivation is sustained over time.

Unlike [Nutrition](./nutrition.md), which separates household planning from personal consumption,
Fitness is entirely **user-scoped** — planning, execution, progress, motivation and active energy
expenditure all belong to an individual user.

Personal data needed for energy calculations (body weight, date of birth and biological sex) is not
owned by Fitness; it belongs to [People](./people.md) and reach Fitness asynchronously via integration events. Overall
energy balance across intake and expenditure belongs to [Health Analytics](./health-analytics.md).

## Use cases

- Browse a curated, app-provided exercise catalog with step-by-step execution instructions and
  optional visual guides or animations.
- Create and manage personal exercises, and optionally share them with other users subject to
  quality review.
- Create and edit reusable workout templates covering strength training, endurance training or
  combinations of both.
- Choose a personal planning mode (weekly goal or calendar-based) and follow a training plan built
  from workout templates.
- Track completed workout sessions — live during training or logged retroactively — based on a
  planned workout, a template, spontaneously without a plan, or as free activities with duration and
  estimated energy expenditure.
- Determine active energy expenditure per completed session, with the option to override the
  estimate with a measured or manual value.
- Track training history and exercise-specific progression over time.
- Stay motivated through a reward system tied to meeting training targets, with support for planned
  breaks.

## Core concepts

### Exercise

A single trainable movement or activity. Exercises are reference data: many reads, comparatively
few writes, and no edit history worth keeping beyond review of shared content.

An exercise carries a name, an optional description, targeted muscle groups or category, a
**measurement type** (such as weight and repetitions, bodyweight repetitions, duration, or distance
and duration), ordered **step-by-step execution instructions**, and an optional visual guide or
animation demonstrating proper form.

The catalog has two sources:

- **Curated exercises**, provided and maintained by the application as the high-quality baseline.
- **User-created exercises**, private by default and editable only by their owner.

A user may **share** a personal exercise with other users. Sharing requires passing a quality review
(automated via AI, human moderation, or a combination of both). Every subsequent edit to a shared
exercise goes through the same review; while an edit is under review, other users continue to see
the last approved version until the new version is approved.

An owner may **unshare** or **delete** a shared exercise at any time. Unsharing behaves like
deletion for other users while keeping the exercise for the owner. When a shared exercise is
removed, it disappears from other users' plans, while historical workout sessions retain a record
of the exercise as it was performed at the time.

### Workout template

A reusable training blueprint that composes exercises in an intended order together with target
parameters (such as sets, target repetitions, duration, distance or rest intervals).

A workout template acts strictly as a template: modifying exercises, sets or values during a
concrete training session does not alter the saved template.

### Training plan

Structures upcoming training for a user by referencing workout templates. A user chooses their
preferred **planning mode** as a Fitness setting:

- **Weekly goal mode:** the user sets a weekly session target (for example three sessions per
  week), optionally paired with preferred training days and an ordered workout rotation. Shifting a
  session to another day within the week keeps the target intact. A week begins on the first day
  of the week the person set in [People](./people.md).
- **Calendar mode:** specific workouts are scheduled onto specific dates over a defined period.

Changing the planning mode does not interrupt a running plan; the new mode takes effect once the
current plan period concludes (whether its target was met or missed).

Like the meal plan in Nutrition, a training plan serves only as a suggestion and never as proof
that training took place.

### Workout session

What a user actually trained, kept strictly separate from what was planned.

A planned workout is only a suggestion. A user can perform it as planned, adjust it on the fly
(swapping exercises, adding or dropping sets, changing values), or explicitly mark it as skipped.
Leaving a planned workout unconfirmed keeps it open: it counts neither as completed nor as skipped,
so history, progression and rewards reflect only explicitly recorded activity.

Training does not require a plan. A user can start or log an unplanned session from a template,
compose exercises spontaneously, or log a **free activity** (such as hiking or football) with
duration and estimated energy expenditure. Sessions can be recorded live while training or entered
retroactively. Free activities contribute to active energy expenditure and activity history, not to
exercise-specific progression.

Each session records the **local calendar day** it counts for, chosen by the person and today by
default, as described in [Patterns](../patterns.md#time-and-calendar-days).

### Active energy expenditure

The active calories burned during a completed workout session. Fitness calculates a default
estimate using the recorded activity together with the current body weight, date of birth and
biological sex cached locally from [People](./people.md), and allows the user to override the value manually (for example with a
reading from a smartwatch). Only explicitly completed sessions contribute to active energy
expenditure. For now, the estimate is calculated for adults only; for a person under 18 it stays
unavailable, and the manual value remains possible.

### Training motivation and rewards

A Fitness-internal gamification layer meant purely to motivate consistent training. It evaluates
progress against the user's active training target — meeting the weekly session count in weekly
goal mode, or completing scheduled sessions in calendar mode — and supports **planned breaks**
(such as vacation or illness) so legitimate pauses do not penalize the user.

## Persistence strategy

**Not yet decided.** Following the per-aggregate rule in [Patterns](../patterns.md):

- **State-stored candidates:** exercises, workout templates, training plans and Fitness settings
  are largely CRUD-shaped, where full edit history has no obvious business value.
- **Event-sourced candidate:** the **workout session** is the strongest Event Sourcing candidate in
  the system. It forms a natural sequence of events (started, exercises and sets logged or adjusted,
  completed or abandoned) whose full history has genuine analytical value.

## Integration events

None yet.

- **Published candidates:** completed, corrected and deleted workout sessions with timing,
  duration, activity summary and active energy expenditure, which
  [Health Analytics](./health-analytics.md) would consume.
- **Consumed candidates:** profile baseline attributes (date of birth, biological sex) and body
  weight recorded, corrected or removed in [People](./people.md), used locally to estimate active energy expenditure
  without synchronous cross-service calls; the time zone and first day of the week from
  [People](./people.md), which define a session's day and the training week; and the removal of a
  person, which erases the personal data Fitness holds about them.

## Open questions

- What are the exact quality criteria and review workflow (AI-assisted, human moderation, or hybrid)
  for sharing user-created exercises? Who reviews shared exercises and maintains the curated
  catalog, and is that review shared with [Nutrition](./nutrition.md) in a context of its own?
- Does the estimate for a retroactively logged session use the latest body weight or the weight
  valid on the day of the session, and is it recalculated when [People](./people.md) corrects a
  weight?
- Is active energy expenditure reported net of the resting expenditure during the session, so that
  [Health Analytics](./health-analytics.md) does not count resting expenditure twice?
- What concrete mechanics and rewards does the motivation system use (streaks, points, badges,
  levels, milestones)?
- How should calendar-mode sessions shifted within the same week interact with reward evaluation?
- Which aggregates besides the workout session, if any, justify Event Sourcing?
- How much exercise-progression analytics lives in Fitness versus
  [Health Analytics](./health-analytics.md)?

