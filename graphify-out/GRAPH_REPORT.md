# Graph Report - UPMS  (2026-12-01)

## Corpus Check
- 162 files · ~1,740,156 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 49 file(s) not represented in the graph (top: .csv 37, (none) 7, .css 3)

## Summary
- 3159 nodes · 8095 edges · 129 communities (103 shown, 26 thin omitted)
- Extraction: 97% EXTRACTED · 3% INFERRED · 0% AMBIGUOUS · INFERRED: 281 edges (avg confidence: 0.85)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `e8d3e68f`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- mermaid_extract.py
- drawio_extract.py
- self_check.py
- ActionResult
- usecase_diagram.py
- _diagram_css_leaf
- decode_xml_references
- UPMS_UseCase_Diagram_Simple.json
- export_svg_document
- upms-simple.json
- normalize_rgba_presentation_attrs
- UPMS_UseCase_Diagram.json
- css_escape
- _CssRule
- _rewrite_start_tags
- upms.json
- mini.json
- normalize_html_entities
- live-browser.js
- connectSSE
- sloplint.mjs
- setLiveState
- validate_data.py
- el
- modern-screenshot.umd.js
- refcheck.mjs
- theme.mjs
- initPageChat
- design_system.py
- connectSSE
- test_data_contracts.py
- AppDbContext
- showToast
- report
- search
- resolveVars
- search_stack
- core.py
- getAttr
- onAnnotDown
- MigrationBuilder
- ref_node_fs
- parseColor
- http
- DateTime
- Payment
- types.ts
- design_system.py
- RtlCliTest
- mountSvelteComponentVariant
- DesignSystemGenerator
- Notification
- Loading
- UPMS.Api.Data
- createLiveBrowserDomHelpers
- sloplint-render.mjs
- showToast
- capture.mjs
- createLiveBrowserSessionState
- OfflineTicket
- compilerOptions
- package.json
- install.mjs
- actOnAgentTarget
- compilerOptions
- clsLits
- twGroup
- picture.mjs
- CatalogRefreshTest
- imagegen.mjs
- checkTailwind
- OfflineTicket
- CatalogDtos.cs
- UPMS.Api.csproj
- install-hook.mjs
- argparse
- IncidentsController
- selector_list_parts
- interface
- tailwind-fail/Hero.tsx
- live-browser-ignores.js
- .oxlintrc.json
- TestThresholdGate
- enableInlineEdit
- interface
- CatalogSummaryLineEndingsTest
- AuthController
- TestStackFlagWithDesignSystem
- App.tsx
- interface
- Feature.vue
- Vendor
- tsconfig.json
- types.ts
- test_design_system_mode.py
- Clock
- Task
- Incident
- HttpPost
- BM25
- AuditLog
- react
- IncidentDtos.cs
- ControllerBase
- BookingService
- _normalize
- TestTextLayoutDataContracts
- ui.tsx
- BookingExpiryService
- AuthContext.tsx
- BookingOptions
- detect_domain
- Badge
- test_skill_script_paths.py
- TestMetricMath
- _row_identities
- TestFixtureValidation
- read_rows
- TestImeGuidance
- tailwind-pass/Hero.tsx

## God Nodes (most connected - your core abstractions)
1. `report()` - 90 edges
2. `search()` - 54 edges
3. `AppDbContext` - 44 edges
4. `trunc()` - 44 edges
5. `resolveVars()` - 42 edges
6. `DesignSystemGenerator` - 38 edges
7. `connectSSE()` - 37 edges
8. `search_stack()` - 36 edges
9. `setLiveState()` - 34 edges
10. `resumeSession()` - 33 edges

## Surprising Connections (you probably didn't know these)
- `TestLightResultOutputCoherence` --uses--> `DesignSystemGenerator`  [INFERRED]
  skills/ui-ux-pro-max/scripts/tests/test_design_system_mode.py → skills/ui-ux-pro-max/scripts/design_system.py
- `TestEndToEndCoherence` --uses--> `DesignSystemGenerator`  [INFERRED]
  skills/ui-ux-pro-max/scripts/tests/test_design_system_mode.py → skills/ui-ux-pro-max/scripts/design_system.py
- `enableInlineEdit()` --indirect_call--> `own()`  [INFERRED]
  skills/impeccable/scripts/live-browser.js → skills/impeccable/scripts/live-browser-dom.js
- `removalOriginalText()` --indirect_call--> `own()`  [INFERRED]
  skills/impeccable/scripts/live-browser.js → skills/impeccable/scripts/live-browser-dom.js
- `Home()` --calls--> `Dashboard()`  [EXTRACTED]
  apps/web/src/App.tsx → apps/web/src/pages/Dashboard.tsx

## Import Cycles
- None detected.

## Communities (129 total, 26 thin omitted)

### Community 0 - "mermaid_extract.py"
Cohesion: 0.06
Nodes (52): analyze(), _block_summary(), classify_shape(), clean_label(), _configure_stdout_utf8(), Diagram, digest(), _discard_nonsemantic() (+44 more)

### Community 1 - "drawio_extract.py"
Cohesion: 0.05
Nodes (51): _aligned(), analyze(), classify_shape(), clean_label(), _configure_stdout_utf8(), _decompress_limited(), digest(), Edge (+43 more)

### Community 2 - "self_check.py"
Cohesion: 0.07
Nodes (26): BalanceParser, canonical_controller(), check_css_references(), check_document_completeness(), check_motion(), check_scripts(), check_svgs(), check_viewbox() (+18 more)

### Community 3 - "ActionResult"
Cohesion: 0.15
Nodes (4): BookingDto, BookingsController, BusDto, VendorsController

### Community 4 - "usecase_diagram.py"
Cohesion: 0.16
Nodes (7): escape(), _boxes_overlap(), choose_grid(), Diagram, Ellipse, text_width(), wrap_text()

### Community 5 - "_diagram_css_leaf"
Cohesion: 0.21
Nodes (11): _animation_component(), _animation_declarations(), _animation_property(), _css_segments(), _diagram_css_leaf(), _has_animation_property(), has_diagram_stylesheet(), namespace_inline_animations() (+3 more)

### Community 6 - "decode_xml_references"
Cohesion: 0.23
Nodes (13): decoded_css_url_fragment(), escape_css_for_xml(), namespace_defs_ids(), markup_ids(), retarget_style_selectors(), rewrite(), rewrite_comment_token(), rewrite_css_urls() (+5 more)

### Community 7 - "UPMS_UseCase_Diagram_Simple.json"
Cohesion: 0.14
Nodes (13): actors, associations, columns, extends, footnote, generalizations, includes, legend (+5 more)

### Community 8 - "export_svg_document"
Cohesion: 0.15
Nodes (9): assert_export_gate(), decode_xml_references(), ensure_viewbox(), ensure_xmlns(), export_svg_document(), find_defs_ids(), main(), slug_for() (+1 more)

### Community 9 - "upms-simple.json"
Cohesion: 0.14
Nodes (13): actors, associations, columns, extends, footnote, generalizations, includes, legend (+5 more)

### Community 10 - "normalize_rgba_presentation_attrs"
Cohesion: 0.22
Nodes (5): _decoded_css_property_text(), normalize_rgba_presentation_attrs(), normalize_tag(), set_root_id(), replace_attr()

### Community 11 - "UPMS_UseCase_Diagram.json"
Cohesion: 0.17
Nodes (11): actors, associations, extends, footnote, generalizations, includes, subtitle, system (+3 more)

### Community 12 - "css_escape"
Cohesion: 0.24
Nodes (7): css_escape(), css_id_token(), starts_name(), retarget(), retarget_root_selector(), root_bound_compound(), scope_selector()

### Community 13 - "_CssRule"
Cohesion: 0.24
Nodes (7): _css_rule_nodes(), _css_rule_tree(), _CssRule, diagram_css_from_html(), _diagram_css_rules(), _html_css_rules(), _keyframe_names()

### Community 14 - "_rewrite_start_tags"
Cohesion: 0.13
Nodes (9): _css_blocks(), extract_first_svg(), html_tokens(), leading_accessibility_end(), mask_opaque_html(), merge_style_into_defs(), _rewrite_start_tags(), _xml_start_tag() (+1 more)

### Community 15 - "upms.json"
Cohesion: 0.17
Nodes (11): actors, associations, extends, footnote, generalizations, includes, subtitle, system (+3 more)

### Community 16 - "mini.json"
Cohesion: 0.18
Nodes (10): actors, associations, extends, generalizations, includes, subtitle, system, theme (+2 more)

### Community 17 - "normalize_html_entities"
Cohesion: 0.70
Nodes (4): normalize_html_entities(), normalize_region(), replace_entity(), replace_in_attribute()

### Community 18 - "live-browser.js"
Cohesion: 0.03
Nodes (150): absolutizeUrls(), addManualContextText(), applyGlobalBarLabelState(), applyOriginalAttrsToSvelteAnchor(), applyPlaceholderSizingStyles(), averageRgb01(), bindEditBadgeProxy(), bufferToBase64() (+142 more)

### Community 19 - "connectSSE"
Cohesion: 0.05
Nodes (85): abortSvelteComponentInjection(), applyParamDefaults(), applyParamValue(), applySavedParamValues(), applySavedSessionMeta(), buildParamsPanel(), checkpointPayload(), clampVariantIndex() (+77 more)

### Community 20 - "sloplint.mjs"
Cohesion: 0.03
Nodes (72): ANSWERED, APP_SKIP, args, BUILD_DIRS, check25(), check62(), check76(), CHECKS (+64 more)

### Community 21 - "setLiveState"
Cohesion: 0.06
Nodes (84): applyEditing(), beginNewLiveConfiguration(), buildInsertPlaceholderSnapshotFromDom(), buildLocatorForLeaf(), buildPickedAnchorSnapshot(), cancelEditing(), cancelEditingToPicking(), cancelInsertConfigure() (+76 more)

### Community 22 - "validate_data.py"
Cohesion: 0.07
Nodes (43): read_rows(), TestAccessibilityGuidance, TestChartsTypographyAndIcons, TestCurrentReactGuidance, TestSemanticColors, _catalog_date(), _check_app_interface_contract(), _check_catalog_contract() (+35 more)

### Community 23 - "el"
Cohesion: 0.07
Nodes (57): actionLabel(), applyConfigureBarChrome(), bindConfigureCountPillTooltip(), bindConfigureInlineControlHover(), bindConfigureModifierPillHover(), buildConfigureActionControl(), buildConfigureCountControl(), buildConfigureRow() (+49 more)

### Community 24 - "modern-screenshot.umd.js"
Cohesion: 0.09
Nodes (53): ae(), be(), bt(), Ce(), Ct(), de(), dt(), _e() (+45 more)

### Community 25 - "refcheck.mjs"
Cohesion: 0.04
Nodes (47): args, AS_JSON, BY_BASE, CANON, catalogFaces, clean, exemplarDir, expectations (+39 more)

### Community 26 - "theme.mjs"
Cohesion: 0.09
Nodes (51): addLog(), ADJUST, args, ASK, BASE_CUSTOM, buildIndex(), check(), contrastOf() (+43 more)

### Community 27 - "initPageChat"
Cohesion: 0.08
Nodes (51): agentHasWorkInFlight(), armPageChatForTyping(), attachSteerFocusDebug(), attachSteerFocusGuard(), buildSteerProcessingDots(), buildSteerQueueHint(), clearSteerAwaitTimer(), clearSteerFocusRecoverTimer() (+43 more)

### Community 28 - "design_system.py"
Cohesion: 0.09
Nodes (13): read_rows(), read_rows(), die(), find_browser(), _has_cycle(), visit(), load_spec(), main() (+5 more)

### Community 29 - "connectSSE"
Cohesion: 0.08
Nodes (48): agentStatusText(), applyLiveBarPreference(), barPaletteForTheme(), brandMarkSvg(), buildDesignHeader(), connectSSE(), cursorForInsertAxis(), designPanelCss() (+40 more)

### Community 30 - "test_data_contracts.py"
Cohesion: 0.09
Nodes (10): apply_decision_rules(), _object_without_duplicates(), parse_decision_rules(), _validate_action(), read_rows(), split_values(), style_identities(), TestGeneratedCatalogContract (+2 more)

### Community 31 - "AppDbContext"
Cohesion: 0.04
Nodes (57): AppDbContext, Routes, RouteStops, StaffProfiles, Stops, Trips, TripStaffAssignments, Route (+49 more)

### Community 32 - "showToast"
Cohesion: 0.17
Nodes (28): clearStoredManualApplyState(), fetchPendingCount(), handleManualEditActivity(), hidePendingApplyDock(), manualApplyLoadingText(), manualApplyStateKey(), manualEditEventForCurrentPage(), numberOrNull() (+20 more)

### Community 33 - "report"
Cohesion: 0.08
Nodes (40): applyWaivers(), appSkip(), baseGate(), check10(), check10Motion(), check11(), check15(), check17() (+32 more)

### Community 34 - "search"
Cohesion: 0.10
Nodes (4): search(), TestSearchDomains, RtlFilterTest, TestStyleTaxonomy

### Community 35 - "resolveVars"
Cohesion: 0.11
Nodes (39): baseSelector(), check1(), check11Lift(), check12(), check15Fade(), check23(), check24a(), check37() (+31 more)

### Community 36 - "search_stack"
Cohesion: 0.09
Nodes (7): search_stack(), TestDiagnosticsContracts, _rows(), TestNativeDesktopStackFreshness, TestTextLayoutRetrieval, _rows(), TestWebStackFreshness

### Community 37 - "core.py"
Cohesion: 0.07
Nodes (19): _contains_phrase(), _domain_keywords(), _exact_stack_identifier(), _file_signature(), _load_csv(), _load_csv_snapshot(), _load_product_keywords(), _load_rows_or_empty() (+11 more)

### Community 38 - "getAttr"
Cohesion: 0.12
Nodes (35): accentedHeads(), accentedWordInHero(), ancestorMap(), capsRatio(), check28(), check3(), check30(), check33() (+27 more)

### Community 39 - "onAnnotDown"
Cohesion: 0.18
Nodes (19): applyPlaceholderDimensions(), beginEditPin(), buildAnnotationsForCapture(), buildPinElement(), cancelEditingPin(), finalizeEditingPin(), initAnnotOverlay(), localCoords() (+11 more)

### Community 40 - "MigrationBuilder"
Cohesion: 0.10
Nodes (8): InitialCreate, AddBookings, AddSrsV11Alignment, BusActiveDefault, AddPaymentAuditVendorPhase2, AddIncidents, AppDbContextModelSnapshot, UPMS.Api.Migrations

### Community 41 - "ref_node_fs"
Cohesion: 0.12
Nodes (10): globalRoot(), script, png, script, main(), OK(), script, dir (+2 more)

### Community 42 - "parseColor"
Cohesion: 0.11
Nodes (30): bannedGradient(), check2(), check29Glow(), check48(), check65(), check7(), firstFamily(), gradientHues() (+22 more)

### Community 43 - "http"
Cohesion: 0.07
Nodes (28): ASPNETCORE_ENVIRONMENT, applicationUrl, commandName, dotnetRunMessages, environmentVariables, launchBrowser, launchUrl, applicationUrl (+20 more)

### Community 44 - "DateTime"
Cohesion: 0.14
Nodes (8): IncidentDto, ReportSummaryDto, RouteReportDto, TripReportDto, VendorReportDto, ReportsController, TripMetric, UPMS.Api.Reports

### Community 45 - "Payment"
Cohesion: 0.12
Nodes (17): Refunds, Refund, Amount, Booking, BookingId, CreatedAt, Id, Payment (+9 more)

### Community 46 - "types.ts"
Cohesion: 0.10
Nodes (26): Empty(), AuditLogDto, AuthResponse, AuthUser, ReportSummaryDto, Role, RouteReportDto, RouteStopDto (+18 more)

### Community 47 - "design_system.py"
Cohesion: 0.06
Nodes (19): ansi_ljust(), _detect_page_type(), format_ascii_box(), add_wrapped(), wrap_text(), format_markdown(), format_page_override_md(), generate_design_system() (+11 more)

### Community 49 - "mountSvelteComponentVariant"
Cohesion: 0.12
Nodes (26): acceptedDomAlreadyClean(), clearHandledWrapperReloadStamp(), commitAcceptedSvelteComponentToDom(), commitAcceptedVariantToDom(), componentModuleCandidates(), deferredRecoverySuperseded(), describeMountFailure(), detectDevServerBase() (+18 more)

### Community 50 - "DesignSystemGenerator"
Cohesion: 0.11
Nodes (3): DesignSystemGenerator, TestReasoningMatch, TestReasoningContract

### Community 51 - "Notification"
Cohesion: 0.07
Nodes (25): JwtOptions, Audience, ExpiryHours, Issuer, Key, JwtService, Notifications, AppUser (+17 more)

### Community 52 - "Loading"
Cohesion: 0.19
Nodes (25): TicketReceipt(), Loading(), PageHeader(), Table(), Td(), Th(), BOARDING_START_MINUTES, bookingStatusLabels (+17 more)

### Community 53 - "UPMS.Api.Data"
Cohesion: 0.14
Nodes (4): UPMS.Api.Auth, UPMS.Api.Catalog, UPMS.Api.Bookings, UPMS.Api.Data

### Community 54 - "createLiveBrowserDomHelpers"
Cohesion: 0.16
Nodes (15): createLiveBrowserDomHelpers(), activeElementDeep(), cloneWithoutChrome(), copyTextViaSelection(), cssId(), liveUiRoot(), makeFrozenAnchor(), raiseHitModal() (+7 more)

### Community 55 - "sloplint-render.mjs"
Cohesion: 0.18
Nodes (21): CHROMES, contrast(), focusRing(), frames(), hideStyles(), inventory(), isUrl(), lineBreaks() (+13 more)

### Community 56 - "showToast"
Cohesion: 0.15
Nodes (19): abandonForeignSession(), abandonSupersededGo(), discardOrphanedSession(), handleDiscard(), injectVariantsFromSource(), isCompiledTemplateSourceFile(), isSvelteComponentManifestPath(), markSessionHandled() (+11 more)

### Community 57 - "capture.mjs"
Cohesion: 0.10
Nodes (15): argv, chrome, CHROMES, HERE, isUrl, made, out, roots (+7 more)

### Community 58 - "createLiveBrowserSessionState"
Cohesion: 0.19
Nodes (17): createLiveBrowserSessionState(), clearHandled(), clearScrollY(), clearSession(), isHandled(), loadSession(), markHandled(), nextCheckpointRevision() (+9 more)

### Community 59 - "OfflineTicket"
Cohesion: 0.11
Nodes (19): OfflineTickets, OfflineTicket, Amount, Id, IssuedAt, IssuedByUser, IssuedByUserId, Method (+11 more)

### Community 60 - "compilerOptions"
Cohesion: 0.10
Nodes (19): compilerOptions, allowArbitraryExtensions, allowImportingTsExtensions, erasableSyntaxOnly, jsx, lib, module, moduleDetection (+11 more)

### Community 61 - "package.json"
Cohesion: 0.09
Nodes (28): devDependencies, oxlint@^1.90.0, tailwindcss@^4.3.5, @tailwindcss/vite@^4.3.5, @types/node@^24.19.2, @types/react@^19.3.0, @types/react-dom@^19.3.0, typescript@~7.0.2 (+20 more)

### Community 62 - "install.mjs"
Cohesion: 0.13
Nodes (14): args, copyDir(), DRY, explicit, FLAGS, has(), HERE, HOME (+6 more)

### Community 63 - "actOnAgentTarget"
Cohesion: 0.29
Nodes (17): actOnAgentTarget(), agentTargetBusyReason(), agentTargetOverlayGone(), agentTargetTaken(), claimAgentTarget(), claimAndActOnAgentTarget(), declineAgentTargetBusy(), declineAgentTargetUnresolvable() (+9 more)

### Community 64 - "compilerOptions"
Cohesion: 0.12
Nodes (16): compilerOptions, allowImportingTsExtensions, erasableSyntaxOnly, lib, module, moduleDetection, noEmit, noFallthroughCasesInSwitch (+8 more)

### Community 65 - "clsLits"
Cohesion: 0.24
Nodes (16): braceEnd(), classCalls(), clsLits(), cutGlued(), jsxPseudo(), el(), js(), jsScan() (+8 more)

### Community 66 - "twGroup"
Cohesion: 0.15
Nodes (16): buildContext(), buildTokens(), check26(), check27(), check34(), checkF16(), importsOf(), linksOf() (+8 more)

### Community 67 - "picture.mjs"
Cohesion: 0.13
Nodes (11): chrome, CHROMES, cssPath, HERE, out, page, roots, [slug, pageArg, yArg] (+3 more)

### Community 69 - "imagegen.mjs"
Cohesion: 0.17
Nodes (7): args, hash, n, prompt, stem, steps, [w, h]

### Community 70 - "checkTailwind"
Cohesion: 0.23
Nodes (12): checkComponentText(), checkTailwind(), closeIndex(), compInner(), directChildren(), tw54(), tw67(), twDataText() (+4 more)

### Community 71 - "OfflineTicket"
Cohesion: 0.05
Nodes (40): Bookings, Payments, Booking, Amount, BoardedAt, CancelledAt, CreatedAt, ExpiredAt (+32 more)

### Community 72 - "CatalogDtos.cs"
Cohesion: 0.07
Nodes (15): RouteDetailDto, RouteDto, RouteStopDto, RouteStopNameRequest, RouteStopRequest, StopDto, TripDto, TripRequest (+7 more)

### Community 74 - "UPMS.Api.csproj"
Cohesion: 0.20
Nodes (7): net8.0, Microsoft.AspNetCore.Authentication.JwtBearer (8.0.*), Microsoft.AspNetCore.Identity.EntityFrameworkCore (8.0.*), Microsoft.EntityFrameworkCore.Design (8.0.*), Microsoft.EntityFrameworkCore.SqlServer (8.0.*), Swashbuckle.AspNetCore (6.6.2), Microsoft.NET.Sdk.Web

### Community 75 - "install-hook.mjs"
Cohesion: 0.22
Nodes (6): args, HERE, hookEntry, ourHook(), settings, withoutOurs()

### Community 76 - "argparse"
Cohesion: 0.39
Nodes (3): exact_size_scale(), main(), rasterize()

### Community 78 - "selector_list_parts"
Cohesion: 0.25
Nodes (4): body_inherited_css(), _css_paint_may_target_descendants(), is_chrome_selector(), selector_list_parts()

### Community 79 - "interface"
Cohesion: 0.25
Nodes (7): dependencies, interface, default_prompts, display_name, short_description, policy, allow_implicit_invocation

### Community 80 - "tailwind-fail/Hero.tsx"
Cohesion: 0.33
Nodes (3): badge, Hero(), HeroProps

### Community 81 - "live-browser-ignores.js"
Cohesion: 0.52
Nodes (6): globToRegex(), matchesScope(), normalizeIgnoreRule(), normalizeIgnoreValue(), pageCandidates(), resolveDetectIgnores()

### Community 82 - ".oxlintrc.json"
Cohesion: 0.33
Nodes (5): plugins, rules, react/only-export-components, react/rules-of-hooks, $schema

### Community 84 - "enableInlineEdit"
Cohesion: 0.33
Nodes (6): collectEditableTextRows(), visit(), enableInlineEdit(), onInlineInput(), removalOriginalText(), wrapMixedContentTextNodes()

### Community 85 - "interface"
Cohesion: 0.33
Nodes (5): interface, display_name, short_description, policy, allow_implicit_invocation

### Community 87 - "AuthController"
Cohesion: 0.09
Nodes (7): AuthController, AuthResponse, LoginRequest, RegisterRequest, RegisterVendorRequest, ActiveStaffFilter, Seed

### Community 89 - "App.tsx"
Cohesion: 0.21
Nodes (11): AdminOnly(), App(), Home(), Protected(), StaffOnly(), VendorOnly(), useAuth(), AppLayout() (+3 more)

### Community 90 - "interface"
Cohesion: 0.50
Nodes (3): interface, display_name, short_description

### Community 92 - "Vendor"
Cohesion: 0.04
Nodes (57): Buses, Vendors, VendorSettlements, BookingStatus, Boarded, Cancelled, Confirmed, Expired (+49 more)

### Community 94 - "types.ts"
Cohesion: 0.16
Nodes (13): StaffPassengerDto, StaffTripDetailDto, StaffTripDto, bookingStatusLabels, methodLabels, offlineStatusLabels, passengerStatusLabel(), passengerTone() (+5 more)

### Community 96 - "test_design_system_mode.py"
Cohesion: 0.06
Nodes (16): _button_outline_text_color(), _contrast_ratio(), _derive_dark_palette(), _filter_anti_patterns_for_mode(), format_master_md(), _palette_is_dark(), _query_wants_dark(), _relative_luminance() (+8 more)

### Community 101 - "Clock"
Cohesion: 0.38
Nodes (4): Clock, Now, IClock, Now

### Community 103 - "Task"
Cohesion: 0.13
Nodes (6): BusesController, BusRequest, RouteRequest, StopRequest, RoutesController, StopsController

### Community 104 - "Incident"
Cohesion: 0.10
Nodes (21): Incidents, Incident, Description, Id, PreviousBusId, ProposedDelayMinutes, ReplacementBus, ReplacementBusId (+13 more)

### Community 105 - "HttpPost"
Cohesion: 0.09
Nodes (11): CreateBookingRequest, StaffController, OfflineTicketRequest, StaffPassengerDto, StaffTripDetailDto, StaffTripDto, CreateStaffMemberRequest, StaffMemberDto (+3 more)

### Community 108 - "BM25"
Cohesion: 0.16
Nodes (5): BM25, _get_bm25(), _suggest_identities(), TestBm25CoreBehavior, TestTokenizer

### Community 109 - "AuditLog"
Cohesion: 0.20
Nodes (10): AuditLogs, AuditLog, Action, ActorId, ActorName, At, Details, Entity (+2 more)

### Community 110 - "react"
Cohesion: 0.15
Nodes (15): dependencies, lucide-react@^1.73.0, react@^19.3.1, react-dom@^19.3.1, react-router-dom@^7.18.5, @tanstack/react-query@^5.107.1, NotificationBell(), useNotifications() (+7 more)

### Community 111 - "IncidentDtos.cs"
Cohesion: 0.14
Nodes (8): ApplyDelayRequest, AssignReplacementRequest, CancelTripFromIncidentRequest, ReportIncidentRequest, ResolveIncidentRequest, IncidentType, Breakdown, Delay

### Community 112 - "ControllerBase"
Cohesion: 0.14
Nodes (5): AuditController, AuditLogDto, AuditService, NotificationDto, NotificationsController

### Community 114 - "_normalize"
Cohesion: 0.22
Nodes (5): _exact_match_diagnostic(), _legacy_successor_guidance(), _normalize(), _stack_query_requests_legacy(), _stack_row_filter()

### Community 116 - "ui.tsx"
Cohesion: 0.18
Nodes (19): adminNav, passengerNav, staffNav, vendorNav, Button(), Card(), cx(), Field() (+11 more)

### Community 118 - "AuthContext.tsx"
Cohesion: 0.17
Nodes (17): AuthContext, AuthProvider(), AuthState, api, ApiError, getStoredUser(), getToken(), request() (+9 more)

### Community 119 - "BookingOptions"
Cohesion: 0.33
Nodes (6): BookingOptions, BoardingStartMinutes, CancellationCutoffMinutes, CashNoShowMinutes, OnlinePaymentHoldMinutes, TimeZoneId

### Community 121 - "Badge"
Cohesion: 0.15
Nodes (12): Badge(), Select(), BusDto, IncidentDto, VendorDto, BusesPage(), IncidentsPage(), statusLabels (+4 more)

### Community 122 - "test_skill_script_paths.py"
Cohesion: 0.38
Nodes (3): resolve(), shipped_invocations(), SkillScriptPathsTest

### Community 124 - "_row_identities"
Cohesion: 0.33
Nodes (3): _exact_row_identity(), _row_identities(), _style_identity()

## Knowledge Gaps
- **214 isolated node(s):** `BoardingStartMinutes`, `CancellationCutoffMinutes`, `CashNoShowMinutes`, `OnlinePaymentHoldMinutes`, `TimeZoneId` (+209 more)
  These have ≤1 connection - possible missing edges. (Counts symbols only; 979 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **26 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `Booking` connect `OfflineTicket` to `ActionResult`, `HttpPost`, `DateTime`, `Payment`, `Notification`, `Vendor`, `AppDbContext`?**
  _High betweenness centrality (0.013) - this node is a cross-community bridge._
- **What connects `BoardingStartMinutes`, `CancellationCutoffMinutes`, `CashNoShowMinutes` to the rest of the system?**
  _214 weakly-connected nodes found - possible missing edges._
- **Should `mermaid_extract.py` be split into smaller, more focused modules?**
  _Cohesion score 0.059097127222982215 - nodes in this community are weakly interconnected._
- **Why does `TripStaffAssignment` connect `AppDbContext` to `HttpPost`, `Vendor`, `DateTime`?**
  _High betweenness centrality (0.012) - this node is a cross-community bridge._
- **Should `drawio_extract.py` be split into smaller, more focused modules?**
  _Cohesion score 0.05040611562350693 - nodes in this community are weakly interconnected._
- **Why does `Trip` connect `AppDbContext` to `OfflineTicket`, `Incident`, `HttpPost`, `DateTime`, `Notification`, `OfflineTicket`, `Vendor`?**
  _High betweenness centrality (0.012) - this node is a cross-community bridge._
- **Should `self_check.py` be split into smaller, more focused modules?**
  _Cohesion score 0.06857142857142857 - nodes in this community are weakly interconnected._