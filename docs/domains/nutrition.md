# Nutrition

The business domain concerned with food and diet.

**Status:** the bounded context is cut but not implemented. The service exists as a skeleton without
domain code, so everything below describes intent rather than shipped behavior.

## Purpose

A user manages the food side of their life here: what ingredients exist and what they contain, how
those ingredients combine into recipes, how recipes are planned over time, what has to be bought
for that plan, what was actually consumed, and which dietary restrictions and preferences apply.

In the initial scope, planning and shopping belong to a **household**, while actual consumption,
nutrient intake and the dietary profile belong to an individual **user**.

Household membership is not owned by Nutrition; it belongs to [People](./people.md) and reaches
Nutrition asynchronously via integration events. Overall energy balance across intake and
expenditure belongs to [Health Analytics](./health-analytics.md). A pantry — tracking what is
already at home — is deliberately **out of scope** for now and may be added later.

## Use cases

- Browse a curated, app-provided ingredient catalog with nutritional values.
- Create and manage personal ingredients, and optionally share them with other users subject to
  quality review.
- Browse curated, app-provided recipes.
- Create and edit personal recipes and optional recipe groups, and optionally share recipes with
  other users subject to quality review.
- Compose household meal plans from recipes and recipe groups over any user-defined period.
- Generate a household shopping list from a meal plan, add manual entries (including non-food items
  such as detergent), and check entries off together with the other household members.
- Record personal consumption — based on a meal plan, spontaneously without a plan, or as free
  entries with estimated nutritional values.
- Calculate personal nutrient intake from recorded consumption.
- Maintain a personal dietary profile: allergies, intolerances, dietary forms (such as vegetarian)
  and food preferences.
- Suggest recipes based on confirmed consumption history (such as recipes not eaten recently or not
  yet recorded as consumed) and on the dietary profile.

## Core concepts

### Ingredient

A single food item together with its nutritional values. Ingredients are reference data: many
reads, comparatively few writes, and no edit history worth keeping beyond review of shared content.

The catalog has two sources:

- **Curated ingredients**, provided and maintained by the application as the high-quality baseline.
  Their nutritional values may be taken from an external food composition database.
- **User-created ingredients**, private by default and editable only by their owner.

Sharing follows the same rules as for [shared content](#shared-content).

### Recipe

The central aggregate of this context. A recipe carries a name, an optional description, an optional
image and a number of servings, and it is composed of **preparation steps**. Each step has a
description and the ingredients it consumes, each with a quantity and a unit.

The ingredient overview of a recipe is derived from its steps rather than entered separately, which
makes it a calculated view rather than stored data.

Like ingredients, recipes have two sources:

- **Curated recipes**, provided globally by the application. They may be taken from an external
  source.
- **User-created recipes**, private by default and editable only by their owner.

Sharing follows the same rules as for [shared content](#shared-content). When a shared recipe is
removed, it disappears from other households' meal plans, while recorded consumption retains a
record of the recipe as it was eaten at the time.

A recipe is the canonical example used throughout the architecture documentation — `Recipe`,
`RecipeId`, `RecipeCreated` — to illustrate aggregates, strongly typed identifiers and domain
events.

### Shared content

A user may **share** a personal ingredient or recipe with other users. Sharing requires passing a
quality review (automated via AI, human moderation, or a combination of both). Every subsequent edit
to shared content goes through the same review; while an edit is under review, other users continue
to see the last approved version until the new version is approved.

An owner may **unshare** or **delete** shared content at any time. Unsharing behaves like deletion
for other users while keeping the content for the owner.

### Recipe group

An optional, user-named template that bundles multiple recipes so recurring combinations can be
scheduled together into a meal slot. A group acts strictly as a template: changing the recipes
scheduled for a concrete day and slot does not modify the saved group.

### Unit

The measure a quantity is expressed in. Units are a **fixed set** provided by the application and
shared across ingredients, recipes and shopping lists; users cannot add or change units.

Units come with **conversions**, so quantities expressed in different units can be combined —
above all when the shopping list aggregates the same ingredient across several recipes.

### Meal plan

Composes recipes for a **household** over a user-defined period rather than a fixed week. Each day
has three meal slots — morning, midday and evening — and each slot can hold any number of recipes.

There is deliberately no mandatory "meal" or "dish" entity between a slot and its recipes, because
what constitutes a single meal is subjective and left to the user.

The meal plan is the basis for the household shopping list and serves as a suggestion when recording
personal consumption.

### Shopping list

Belongs to a **household** and is edited by all of its members together.

Its entries are derived from a meal plan — what has to be bought, aggregated across the recipes it
contains and converted into common units — and can be supplemented with **manual entries**,
including items that are not food at all (such as detergent).

Any member can check entries off while shopping. A change made by one member reaches the other
members' open clients promptly, so several people can shop from the same list at the same time.

### Consumption

What a **user** actually ate, kept strictly separate from what was planned.

A planned meal slot is only a suggestion. A user can confirm it as planned, adjust it (deselecting,
replacing or adding recipes) or explicitly mark the slot as nothing eaten. Leaving a planned slot
unconfirmed keeps it open: it counts neither as consumed nor as skipped, so nutrient intake and
recipe history reflect only explicitly recorded consumption.

Consumption does not require a plan entry. A user can record unplanned recipes, ingredients or free
entries with estimated nutritional values (such as restaurant or takeaway food) at any time. Free
entries contribute to nutrient intake, not to recipe history or recipe suggestions.

Each consumption records the **local calendar day** it counts for, chosen by the person and today by
default, as described in [Patterns](../patterns.md#time-and-calendar-days).

### Dietary profile

A user's **allergies**, **intolerances**, **dietary forms** (such as vegetarian or vegan) and food
**preferences**. Together with confirmed consumption history, the dietary profile drives recipe
suggestions.

## Persistence strategy

**Not yet decided.** Following the per-aggregate rule in [Patterns](../patterns.md):

- **State-stored candidates:** ingredients, units, recipes, recipe groups, meal plans, shopping
  lists and dietary profiles are largely CRUD-shaped, where full edit history has no obvious
  business value.
- **Event-sourced candidate:** **consumption**, which is append-only by nature and whose history of
  recordings and corrections feeds nutrient intake over time.

## Integration events

None yet.

- **Published candidates:** recorded, corrected and deleted consumption carrying its nutritional
  values, and meal slots explicitly marked as nothing eaten, which
  [Health Analytics](./health-analytics.md) would consume. Recipes themselves stay inside
  Nutrition.
- **Consumed candidates:** household membership changes from [People](./people.md), used to scope
  meal plans and shopping lists without synchronous cross-service calls; the time zone from
  [People](./people.md), which defines a consumption's day; and the removal of a person, which
  erases the personal data Nutrition holds about them.

## Open questions

- Which external food composition database supplies the curated ingredients? Free candidates are the
  Swiss Food Composition Database (free download and API, commercial use allowed with source
  attribution), the German Bundeslebensmittelschlüssel 4.0 (free since version 4.0), USDA
  FoodData Central (public domain, free API with key) and Open Food Facts (open database of packaged
  products). Must be decided at the latest when the ingredient catalog is implemented.
- Which external source, if any, supplies curated recipes?
- What are the exact quality criteria and review workflow (AI-assisted, human moderation, or hybrid)
  for sharing ingredients and recipes — and is it the same as for exercises in
  [Fitness](./fitness.md)? Who reviews shared content and maintains the curated catalog, and does
  that review become a context of its own?
- What happens to other users' recipes when a shared ingredient they use is unshared or deleted?
- Which recipes can household members use in the shared meal plan — only shared and curated ones,
  or also each member's private recipes?
- How are conversions between units of different kinds handled (such as one piece or one tablespoon
  into grams), given that they depend on the ingredient?
- How does a shopping-list change reach other members' open clients, given that the BFF exposes REST
  to the frontend?
- How does the dietary profile affect the shared household meal plan — for example warnings when a
  planned recipe conflicts with one member's allergy? Allergies and intolerances are personal health
  data, and [People](./people.md) states that household membership never grants access to it.
- How does [Health Analytics](./health-analytics.md) tell a day with nothing eaten from a day that
  was simply not recorded — through explicitly skipped meal slots alone, or through a day the user
  marks as fully recorded?
- Which aggregates besides consumption, if any, justify Event Sourcing?
- Does nutrient intake stay in this context or become its own, and where does it end and the
  nutrient trends of [Health Analytics](./health-analytics.md) begin?
