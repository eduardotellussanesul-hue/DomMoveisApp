import { CapacitorConfig } from '@capacitor/cli';

const config: CapacitorConfig = {
  appId: 'com.dommoveis.app',
  appName: 'DomMoveisApp',
  webDir: 'dist',
  server: {
    cleartext: true,
    allowNavigation: ['177.153.33.15']
  },
  plugins: {
    CapacitorHttp: {
      enabled: true
    }
  }
};

export default config;