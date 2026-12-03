# People

The business domain concerned with who a person is inside VitalSync, how their body measurements
and daily activity evolve over time, which household they belong to, who may view their personal
data, and their cross-domain defaults.

**Status:** the bounded context is cut but not implemented. The service exists as a skeleton without
domain code, so everything below describes intent rather than shipped behavior. Implementation
starts with the profile, body measurements and daily activity, the time zone and first day of the
week, and removing a person; households and data sharing follow later.

## Purpose

Nutrition, Fitness and Health Analytics all depend on facts about the person using the application
— body measurements and daily activity level for energy calculations and trends, household
membership for shared meal planning and shopping, explicit data-sharing grants for viewing another
person's data, and personal defaults that span the whole application. People owns these facts as
the single source of truth and publishes changes asynchronously via integration events so no other
service ever queries it synchronously.

People is **not an authentication service**. Login, credentials and tokens are handled by an
identity provider as outlined in the [Hosting roadmap](../hosting-roadmap.md). People maps the
authenticated identity to a person identifier of its own and owns only the domain-level
representation of the person.

Domain-specific goals (such as target weight or calorie targets), training level, injuries,
allergies, intolerances and dietary forms are deliberately **out of scope** here; they belong to the
domain that gives them meaning — health goals to [Health Analytics](./health-analytics.md), and
allergies, intolerances and dietary forms to [Nutrition](./nutrition.md).

## Use cases

- Maintain a personal profile (display name and optional baseline physiological attributes such as
  date of birth and biological sex).
- Record and correct body measurements and everyday activity level over time — initially body
  weight, height and daily activity level (such as sedentary office work versus physically demanding
  work), all tracked as histories.
- Manage household membership: invite or accept members into a shared household, remove members and
  leave a shared household.
- Grant and revoke explicit permission for other people — inside or outside the household — to view
  personal data in downstream contexts.
- Maintain user-level application defaults that do not belong to any single business domain (such as
  the time zone, the first day of the week and the preferred colour theme), while allowing
  individual devices to override them locally where that makes sense.
- Remove a person, erasing their personal data in every context.

## Core concepts

### Person

The domain representation of an authenticated user. It carries a display name and optional
slow-changing physiological baseline attributes — **date of birth** and **biological sex** — needed
by downstream formulas.

All physiological attributes are optional. If they are missing, automatic calculations in
downstream contexts (such as energy expenditure estimates or baseline energy needs) simply remain
unavailable without blocking use of the application.

### Person identifier

Every person is identified by a **person identifier** that People generates. People keeps the
mapping from the authenticated identity to it, and every other context names a person by the person
identifier alone — in its own data, in every integration event and in every call it receives. The
identity provider can therefore change without touching any context but People, and no context
other than People ever sees an identity-provider value.

People creates the person the first time an authenticated identity is mapped.

### Body measurement and daily activity

Timestamped physical and lifestyle facts about a person over time. In the initial scope this covers
**body weight**, **height** and **daily activity level** (non-exercise everyday movement such as
sedentary versus physically active work), all recorded as histories rather than overwritten single
values so growth, job changes and long-term trends remain accurate across past periods.

Each entry records the instant it was recorded and the **local calendar day** it counts for, as
described in [Patterns](../patterns.md#time-and-calendar-days): the person chooses the day, so
yesterday's weight can be entered today, and without a choice it is today.

- **One value per day.** Weight, height and daily activity level each hold at most one value per
  calendar day.
- **A second value corrects the first.** Recording a value for a day that already has one replaces
  it as a correction. The replaced value stays in the event-sourced history.
- **A value holds until the next one.** Each value applies from its day until a later day has a
  value of its own. The current value is the one with the latest day, not the one recorded last, so
  entering yesterday's weight never replaces today's.

Downstream contexts take only what they need from these events — for example,
[Fitness](./fitness.md) keeps the current weight together with date of birth and biological sex
locally for active energy estimates, while [Health Analytics](./health-analytics.md) retains the
full history for trends and energy balance.

### Household

A group of people who share household-scoped features — initially meal planning and shopping lists
in [Nutrition](./nutrition.md).

An invariant simplifies every downstream context: **every person belongs to exactly one household
at all times.** A person living alone implicitly has their own single-person household, which does
not need to be surfaced in the user interface. Joining a shared household moves the person out of
their single-person household; leaving a shared household places them back into a new single-person
household.

Household membership strictly concerns shared planning and shopping — it **never** grants automatic
access to another member's personal health or analytics data.

### Member

A person's membership inside a household, defining their role and standing within that household
(for example, distinguishing household administration from regular membership). Household roles
govern household management only, not personal data visibility.

### Data sharing

An explicit, revocable permission granted by one person to another person — regardless of whether
they share a household — allowing read access to personal data in downstream contexts (such as
[Health Analytics](./health-analytics.md)). Sharing with one's household may be offered as a
convenience, while always remaining an explicit opt-in choice of the data owner.

Separating data sharing from household membership keeps privacy clear by default and covers
relationships outside the household (such as family members living apart, coaches or healthcare
professionals) through one consistent mechanism.

### Preferences

User-level default settings that apply across the application rather than inside a single business
domain. Device-specific overrides remain local to the device rather than being managed server-side.

- **Time zone** — the zone in which the person's local calendar day is determined.
- **First day of the week** — where a week begins for weekly goals and overviews.
- **Colour theme** — the preferred appearance of the application.

The time zone and the first day of the week are owned here so that [Nutrition](./nutrition.md),
[Fitness](./fitness.md) and [Health Analytics](./health-analytics.md) share one definition of
"day" and "week". Both have
defaults suited to Switzerland, so a person who never sets them still gets consistent days and
weeks.

### Removing a person

Removing a person erases their personal data **physically**, in People and in every other context.
Nothing is kept in encrypted or anonymized form.

- **Everything is found by person identifier.** Every context stores the personal data it holds so
  that it can be found by the person identifier alone.
- **Every context erases completely.** People publishes that the person was removed, and each
  context deletes what it holds about that person from its write database, its event store and its
  read database. An event-sourced stream is deleted as a whole.
- **Backups do not bring data back.** Backups expire after a bounded retention period, and every
  context, People included, keeps the identifiers of the persons it has erased so that it can apply
  its erasures again after a restore, as described in [Patterns](../patterns.md#erasing-personal-data)
  and [Hosting](../hosting.md#backups).

## Persistence strategy

Following the per-aggregate rule in [Patterns](../patterns.md):

- **State-stored:** the person and the preferences are CRUD-shaped, where full edit history has no
  clear business value.
- **Event-sourced:** the **body measurement history** — weight, height and daily activity level over
  time, one stream per person — is append-only by nature and carries genuine analytical value,
  including retroactive corrections.
- **State-stored candidates, not yet decided:** household membership and active sharing grants.

## Integration events

People acts primarily as an upstream publisher for the other bounded contexts. Its routing keys take
the form `people.<event>`, and every event names the person by person identifier.

- **Published:**
  - Profile created or changed, including the baseline physiological attributes — consumed by
    [Fitness](./fitness.md) and [Health Analytics](./health-analytics.md).
  - Body weight, height or daily activity level recorded or corrected — consumed by
    [Fitness](./fitness.md) (current body weight) and [Health Analytics](./health-analytics.md)
    (full time series).
  - Time zone changed — consumed by [Nutrition](./nutrition.md) and [Fitness](./fitness.md) to
    determine the day of a consumption or a session.
  - First day of the week changed — consumed by [Fitness](./fitness.md) and
    [Health Analytics](./health-analytics.md).
  - Person removed — consumed by [Nutrition](./nutrition.md), [Fitness](./fitness.md) and
    [Health Analytics](./health-analytics.md), each erasing the personal data it holds about that
    person.
- **Published candidates, not yet decided:**
  - Household created, member joined, or member left (household changed) — consumed by
    [Nutrition](./nutrition.md) to scope meal plans and shopping lists.
  - Data sharing granted, updated or revoked — consumed by
    [Health Analytics](./health-analytics.md) (and other contexts if shared later) to enforce
    read-only visibility without synchronous cross-service calls.
- **Consumed:** none expected initially.

## Open questions

- How should **managed or dependent people** (such as children or relatives who cannot manage their
  own accounts and sharing settings) be modeled later — separate accounts with a guardian
  relationship, or managed profiles?
- What happens to existing household data in [Nutrition](./nutrition.md) (such as meal plans and
  shopping lists) when a person joins another household, leaves a shared household, or when the
  last member leaves?
- Which roles and permissions exist for a household member (inviting, removing members,
  transferring ownership)?
- How does joining a household work (invitation link, code, or direct invitation)?
- How granular should data-sharing grants be (whole analytics overview versus specific areas such
  as nutrition, fitness or body metrics)?
- Which additional body measurements, if any, should join weight, height and daily activity level
  later?
- Which further cross-domain preferences belong here beyond the time zone, the first day of the
  week and the colour theme?
- How does exporting a person's data on request work across all contexts, as health data requires
  under data-protection law?
- Should a dedicated data-protection capability later hold the record of erasures and exports,
  instead of each context keeping its own?
- Who delivers notifications such as household invitations or newly granted data sharing — People
  itself, or a separate notification capability shared by all contexts?
