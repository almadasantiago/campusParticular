import { createSlice } from '@reduxjs/toolkit'

type AuthStatus = 'checking' | 'authenticated' | 'unauthenticated'

interface AuthState {
  status: AuthStatus
}

const initialState: AuthState = {
  status: 'checking',
}

const authSlice = createSlice({
  name: 'auth',
  initialState,
  reducers: {
    sessionChecking(state) {
      state.status = 'checking'
    },
    sessionAuthenticated(state) {
      state.status = 'authenticated'
    },
    sessionUnauthenticated(state) {
      state.status = 'unauthenticated'
    },
  },
})

export const {
  sessionChecking,
  sessionAuthenticated,
  sessionUnauthenticated,
} = authSlice.actions

export default authSlice.reducer