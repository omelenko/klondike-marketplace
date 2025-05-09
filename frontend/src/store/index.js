import { createStore } from 'vuex';
import auth from './modules/auth';
import loading from './modules/loading';
import categories from './modules/categories';

export default createStore({
  modules: {
    auth,
    loading,
    categories
  }
});
