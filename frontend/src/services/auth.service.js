import axios from 'axios';

const API_URL = '/api/auth/';

class AuthService {
  async login(username, password) {
    try {
      console.log('Attempting login for user:', username);

      const response = await axios.post(API_URL + 'login', {
        username,
        password
      });

      // Log the entire response for debugging
      console.log('Full login response:', response);
      console.log('Response data:', response.data);

      // Check if we have a response with data
      if (!response || !response.data) {
        console.error('Empty response or no data');
        throw new Error('Empty response from server');
      }

      // Get the data from the response
      const data = response.data;

      // Simplified approach - the backend now returns { token, user } directly
      const token = data.token;
      const user = data.user;

      // Validate token
      if (!token) {
        console.error('No token in response:', data);
        throw new Error('No authentication token received');
      }

      // Validate user data
      if (!user) {
        console.error('No user data in response:', data);
        throw new Error('No user data received');
      }

      // Log user data for debugging
      console.log('User data from login:', user);
      console.log('User role:', user.role);

      // Store authentication data
      localStorage.setItem('user', JSON.stringify(user));
      localStorage.setItem('token', token);

      // Return the auth data
      return {
        token: token,
        user: user
      };
    } catch (error) {
      console.error('Login error:', error);
      if (error.response) {
        console.error('Error response data:', error.response.data);
        console.error('Error response status:', error.response.status);
      }

      // Clear any potentially corrupted auth data
      localStorage.removeItem('user');
      localStorage.removeItem('token');
      throw error;
    }
  }

  logout() {
    localStorage.removeItem('user');
    localStorage.removeItem('token');
  }

  async register(user) {
    return axios.post(API_URL + 'register', {
      username: user.username,
      email: user.email,
      password: user.password,
      firstName: user.firstName,
      lastName: user.lastName
    });
  }
}

export default new AuthService();



