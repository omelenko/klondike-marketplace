import AuthService from '../../services/auth.service';

const user = JSON.parse(localStorage.getItem('user'));
const initialState = user
  ? { status: { loggedIn: true }, user }
  : { status: { loggedIn: false }, user: null };

export default {
  namespaced: true,
  state: initialState,
  getters: {
    isLoggedIn: state => state.status.loggedIn,
    user: state => state.user,
    isAdmin: state => {
      if (!state.user) return false;

      // Since the database has "Admin" as the role value, check for exact match
      // and also handle case-insensitive comparison as a fallback
      const role = state.user.role;

      // Log the role for debugging
      console.log('Role in isAdmin getter:', role);

      if (typeof role === 'string') {
        // Check for exact match first
        if (role === 'Admin') return true;

        // Then try case-insensitive match
        if (role.toLowerCase() === 'admin') return true;
      } else if (typeof role === 'number') {
        // Handle enum value (3 = Admin)
        return role === 3;
      }

      return false;
    }
  },
  actions: {
    async login({ commit }, { username, password }) {
      try {
        // Validate input
        if (!username || !password) {
          throw new Error('Username and password are required');
        }

        // The auth service now returns { token, user } directly
        const authData = await AuthService.login(username, password);

        console.log('Auth data received from service:', authData);

        // Validate auth data
        if (!authData || !authData.token || !authData.user) {
          console.error('Invalid auth data from service:', authData);
          commit('loginFailure');
          throw new Error('Authentication failed');
        }

        // Pass the auth data to the mutation
        commit('loginSuccess', authData);
        return Promise.resolve(authData);
      } catch (error) {
        console.error('Login action error:', error);
        commit('loginFailure');
        return Promise.reject(error);
      }
    },
    async register({ commit }, user) {
      try {
        const response = await AuthService.register(user);
        commit('registerSuccess');
        return Promise.resolve(response.data);
      } catch (error) {
        commit('registerFailure');
        return Promise.reject(error);
      }
    },
    logout({ commit }) {
      AuthService.logout();
      commit('logout');
    }
  },
  mutations: {
    loginSuccess(state, authData) {
      // Log the auth data for debugging
      console.log('Login success mutation with data:', authData);

      // Make sure we have user data
      if (!authData || !authData.user) {
        console.error('Missing user data in loginSuccess mutation');
        return;
      }

      state.status.loggedIn = true;
      state.user = authData.user;

      // Log the updated state
      console.log('Updated auth state:', state);
    },
    loginFailure(state) {
      state.status.loggedIn = false;
      state.user = null;
    },
    registerSuccess(state) {
      state.status.loggedIn = false;
    },
    registerFailure(state) {
      state.status.loggedIn = false;
    },
    logout(state) {
      state.status.loggedIn = false;
      state.user = null;
    }
  }
};



