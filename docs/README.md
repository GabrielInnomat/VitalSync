# Documentation

How VitalSync works: its architecture, the patterns it applies, the technologies it is built on, and
the business domains it covers. Implementation detail deliberately stays out — that belongs in the
code, or in the [Thessera](./technologies.md) repository for anything the platform packages provide.

## The system

- **[Architecture](./architecture.md)** — how the system is put together: the tiers, the
  communication rules between them, the anatomy of a service, the database topology and the runtime
  composition.
- **[Patterns](./patterns.md)** — how a service is built inside: Domain-Driven Design, CQRS, the
  persistence strategies, the read side and integration events.
- **[Technologies](./technologies.md)** — what the system is built on and why each product was
  chosen.
- **[Hosting](./hosting.md)** — where the system runs today, what runs there, who can reach which
  part of it and how its data is backed up.
- **[Hosting roadmap](./hosting-roadmap.md)** — the stages the hosting grows through, what triggers
  each one and what each changes.
- **[Testing](./testing.md)** — what is tested at which level, and the principles behind it.
- **[Design System](./design-system/README.md)** — the token architecture, the accessibility rules the
  colors are held to, and the conventions that no token can enforce on its own.

## The business

- **[People](./domains/people.md)** — personal profiles, body measurements and daily activity over
  time, households, explicit data sharing and cross-domain user preferences.
- **[Nutrition](./domains/nutrition.md)** — ingredients, recipes, meal plans, shopping lists,
  consumption, nutrient intake and dietary profiles.
- **[Fitness](./domains/fitness.md)** — exercises, workout templates, training plans, workout
  sessions, active energy expenditure and training motivation.
- **[Health Analytics](./domains/health-analytics.md)** — trends, energy balance and goal tracking
  combined from People, Nutrition and Fitness.

Each domain document defines its own vocabulary, because a ubiquitous language belongs to its
bounded context.

## Reference

- **[Glossary](./glossary.md)** — the cross-cutting terms the documents above use.
