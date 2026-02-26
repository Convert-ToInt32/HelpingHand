# HelpingHand Mobile (React Native – Android)

Run the React Native CLI to scaffold the app (if not already done):

```bash
npx @react-native-community/cli@latest init HelpingHandMobile --directory apps/mobile
```

Then install env support and use the right env file per build:

```bash
cd apps/mobile
npm install react-native-config
```

- **Dev:** `ENVFILE=.env.dev npx react-native run-android`
- **Staging:** `ENVFILE=.env.staging npx react-native run-android`
- **Prod:** `ENVFILE=.env.prod npx react-native run-android`

Add to `android/app/build.gradle` (inside `defaultConfig`):

```gradle
resValue "string", "build_config_package", "com.helpinghandmobile"
```

And apply the plugin at the top of the file (after other apply statements):

```gradle
apply from: project(':react-native-config').projectDir.getPath() + "/dotenv.gradle"
```

In JS/TS, read vars with: `import Config from 'react-native-config'; Config.API_URL`
