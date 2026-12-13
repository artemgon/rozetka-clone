import { createSlice, type PayloadAction } from '@reduxjs/toolkit';

export type Language = 'ua' | 'en';

interface SettingsState {
  language: Language;
}

const initialState: SettingsState = {
  language: (localStorage.getItem('rozetka_lang') as Language) || 'ua',
};

const settingsSlice = createSlice({
  name: 'settings',
  initialState,
  reducers: {
    setLanguage(state, action: PayloadAction<Language>) {
      state.language = action.payload;
      localStorage.setItem('rozetka_lang', action.payload);
    },
  },
});

export const { setLanguage } = settingsSlice.actions;
export default settingsSlice.reducer;