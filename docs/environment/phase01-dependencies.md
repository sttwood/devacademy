# Phase01 Dependency Inventory

Source registry.npmjs.org, api.nuget.org; exact versions pinned and lockfiles committed only if separately approved. Project-local installation only.

| npm package | Exact version |
|---|---|
| next | 16.5.3 |
| react | 19.3.1 |
| react-dom | 19.3.1 |
| @base-ui/react | 1.10.0 |
| class-variance-authority | 0.7.1 |
| clsx | 2.1.1 |
| tailwind-merge | 3.7.3 |
| lucide-react | 1.95.0 |
| typescript | 6.0.3 |
| @types/node | 24.19.5 |
| @types/react | 19.3.4 |
| @types/react-dom | 19.3.0 |
| tailwindcss | 4.3.5 |
| @tailwindcss/postcss | 4.3.5 |
| postcss | 8.5.35 |
| eslint | 9.39.5 |
| eslint-config-next | 16.5.3 |
| prettier | 3.10.3 |
| vitest | 5.1.2 |
| @testing-library/react | 16.3.3 |
| @testing-library/dom | 10.4.2 |
| @testing-library/jest-dom | 8.0.0 |
| jsdom | 31.3.0 |
| @playwright/test | 1.66.1 |

NuGet: EF Core Sqlite/Design/MVC.Testing/OpenAPI and localdotnet-ef10.0.16, xUnit2.9.3, runner4.0.2, TestSDK18.13.0. Actual package graphs in packages.lock.json. Native .NET and UI licenses are checked from official package metadata; no cloud/runtimeimages.

Compatibility corrections: TypeScript7 rejected for NextESLint peer<6.1; TS6.0.3 selected. ESLint10.17.0 initially installed but actual plugin peers reject10; changed to9.39.5 without force. npm full peer verification must pass. ESLint9 is registry-deprecated/EOL: retained only because this pinned Nextplugin graph requires9; document maintenance risk and revisit compatible upstream tooling before later release. No security rule disabled.

npm audit afterinstallation:0known vulnerabilities. Backend NuGet transitive inventory reportednone. These checks are timestamped observations, not a security guarantee. BrowserChromium161 installed underdata/playwright; no globalbrowsers required.
