# Game design document

## Premise and promise
Department of Order is a fictional dystopian satire with the player on the side of a visibly oppressive institution. The player wants to climb from records clerk to senior official, not secretly rescue the resistance. The fantasy is wielding bureaucratic power, seeing the capital physically change and discovering that rival officials can turn the same machinery against the player. The narrative has consequences, not a compulsory redemption arc. All names, organizations, city geography, laws, currency and characters are fictional.

## Design pillars
1. **Power you can walk through:** real 3D offices, outdoor streets, transit landmarks and visible changes, not a series of disconnected menus.
2. **One more decision:** each work shift has a finite queue, deadlines, competing directives, scarce abstract resources and imperfect information.
3. **Institutional horror with black comedy:** the sterile architecture and absurd forms contrast with personal stories and changing streets.
4. **Villain viewpoint, not a practical playbook:** invented policy cards, narrative flags and aggregate fantasy variables. No real-person information, surveillance infrastructure, actionable methods for suppressing actual populations, geodata or real political identities.
5. **Petty power:** the government makes daily life worse for small, vain reasons. Every case, decree and headline needs three parts: an ordinary comfort that somebody loses, a petty real cause, and an official excuse that nearly makes sense. Kinder options carry a mean catch. The joke is always on the officials. Ten public improvements are announced, one a day, and none is ever repealed.
6. **Make choices matter:** promotions, rivalries, physical environments and endings respond; avoid a binary good/evil meter.

## World
Capital city of Veyr, the Ministry of Civic Continuity. Start in the Archive Quarter: concrete ministry tower, monumental plaza, narrow storefront streets, tram rails and rain-stained concrete. Later unlock Lantern Ward (dense apartment/market zone) and Iron Ring (industrial transit). Fictional opposition group the Unwritten appears in authored story events, alongside bureaucratic rivals. The visual world changes because of abstract game state, not a real-world simulation.

## Player and gameplay
First-person walking, inspect props, use desk terminal, meet supervisor, converse with workers, read letters and memos. Day One lasts 10–15 minutes: street arrival -> check in -> enter office -> briefing -> triage eight curated case cards -> interruptions -> optional visit to lobby -> sign end-of-day report -> return to altered street -> next-day tease. Distinct cases might include a ration allocation puzzle, a conflicting maintenance order, a contradictory ministry decree, or a rival's missing paperwork. Abstract choices: approve/return/queue and choose between fictional policy cards; consequences explicitly expressed as game points, story flags and environmental variants.

## Systems
- Day clock moves with decisions or story scenes, not idle real-time waiting. Pause anywhere.
- State: day, rank, fictional credits, regime stability, institutional loyalty, city services, tension, rival trust, story flags, seed. Values bounded (0–100 where appropriate). Two credits have to be left each evening for the Director's biscuits, so paying the most every time is not a safe habit. Choices have visible short-term costs and uncertain authored future events; no real-world inference.
- State transitions: terminal submits typed command -> deterministic simulation -> domain event -> UI and world observe snapshot. Day ends once quotas/time/explicit finish checked.
- Rank: Clerk -> Commissioner -> Director. Unlock upgraded offices, new abstract case categories and higher stakes. Demotion/institutional betrayal remain possible.
- Stories: supervisor Irena Vale offers advancement; clerk Oren Malk questions inconsistency; rival Director Sable presents impossible targets; fictional residents have authored reactions. No real people or real voices.
- Outcomes: promotion, cold consolidation, internal betrayal, or collapse. Player is still the villain even when a choice creates less suffering for strategic or personal reasons.
- Campaign: 10 authored shifts, 2–3 hours indicative target (to validate after Day One), three districts, at least 40 authored cases including 12 dilemmas, 8–12 recurring fictional characters, and at least 3 endings. One playable save slot in slice; multiple slots later. No multiplayer, backend, generated live news, PvP, open-world driving, real-world policing, firearms simulation, full destruction or paid content in initial scope.

## Success criteria
A real Windows executable opens offline; first-person exploration feels solid; environment is visually distinctive; eight cases and three conversations produce tangible state and story differences; HUD/terminal readable; end-of-day report and return-to-street loop; save/continue; on-screen instructions and graphics/audio/accessibility settings. Day One is integrated before campaign tasks become eligible. D44 requires the actual integrated vertical slice to pass the objective quality bar before expansion. The requested single-run execution can proceed after this internal gate; final public release still requires owner approval.
