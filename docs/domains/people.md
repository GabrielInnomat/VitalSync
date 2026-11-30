# People

The business domain concerned with who a person is inside VitalSync, how their body measurements
and daily activity evolve over time, which household they belong to, who may view their personal
data, and their cross-domain defaults.

**Status:** the bounded context is cut but not implemented. The service exists as a skeleton without
domain code, so everything below describes intent rather than shipped behavior.

## Purpose

Nutrition, Fitness and Health Analytics all depend on facts about the person using the application
— body measurements and daily activity level for energy calculations and trends, household
membership for shared meal planning and shopping, explicit data-sharing grants for viewing another
person's data, and personal defaults that span the whole application. People owns these facts as
the single source of truth and publishes changes asynchronously via integration events so no other
service ever queries it synchronously.

People is **not an authentication service**. Login, credentials and tokens are handled by an
identity provider as outlined in the [Hosting roadmap](../hosting-roadmap.md). People links to the
authenticated identity by user identifier and owns only the domain-level representation of the
person.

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
  the preferred colour theme), while allowing individual devices to override them locally.

## Core concepts

### Person

The domain representation of an authenticated user. It carries a display name and optional
slow-changing physiological baseline attributes — **date of birth** and **biological sex** — needed
by downstream formulas.

All physiological attributes are optional. If they are missing, automatic calculations in
downstream contexts (such as energy expenditure estimates or baseline energy needs) simply remain
unavailable without blocking use of the application.

### Body measurement and daily activity

Timestamped physical and lifestyle facts about a person over time. In the initial scope this covers
**body weight**, **height** and **daily activity level** (non-exercise everyday movement such as
sedentary versus physically active work), all recorded as histories rather than overwritten single
values so growth, job changes and long-term trends remain accurate across past periods.

Downstream contexts take only what they need from these events — for example,
[Fitness](./fitness.md) keeps the latest weight together with date of birth and biological sex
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
domain (such as the preferred colour theme). Device-specific overrides remain local to the device
rather than being managed server-side.

## Persistence strategy

**Not yet decided.** Following the per-aggregate rule in [Patterns](../patterns.md):

- **State-stored candidates:** person profile, preferences, household membership and active sharing
  grants are largely CRUD-shaped, where full edit history has no clear business value.
- **Event-sourced candidate:** **body measurements and daily activity** (weight, height and daily
  activity level over time) are append-only by nature and carry genuine analytical value, including
  retroactive corrections.

## Integration events

None yet. People acts primarily as an upstream publisher for the other bounded contexts.

- **Published candidates:**
  - Profile created or baseline physiological attributes updated — consumed by
    [Fitness](./fitness.md) and [Health Analytics](./health-analytics.md).
  - Body weight, height or daily activity level recorded or corrected — consumed by
    [Fitness](./fitness.md) (latest body weight) and [Health Analytics](./health-analytics.md)
    (full time series).
  - Household created, member joined, or member left (household changed) — consumed by
    [Nutrition](./nutrition.md) to scope meal plans and shopping lists.
  - Data sharing granted, updated or revoked — consumed by
    [Health Analytics](./health-analytics.md) (and other contexts if shared later) to enforce
    read-only visibility without synchronous cross-service calls.
  - Person removed (account closed) — consumed by [Nutrition](./nutrition.md),
    [Fitness](./fitness.md) and [Health Analytics](./health-analytics.md), each erasing the
    personal data it holds about that person.
- **Consumed candidates:** none expected initially.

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
- Which exact cross-domain preferences belong here beyond the colour theme? The **time zone** and
  the **first day of the week** are strong candidates, because [Fitness](./fitness.md) (weekly
  goals) and [Health Analytics](./health-analytics.md) (daily summaries, weekly overviews) need the
  same definition of "day" and "week".
- Which identifier do integration events carry to name a person — the identity provider's user
  identifier or a People-owned person identifier — given that the other contexts speak of the
  "user"?
- How do closing an account, erasing personal data and exporting it on request work across all
  contexts, as health data requires under data-protection law?
- Who delivers notifications such as household invitations or newly granted data sharing — People
  itself, or a separate notification capability shared by all contexts?
