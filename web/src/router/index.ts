import { createRouter, createWebHistory } from 'vue-router'

const router = createRouter({
  history: createWebHistory(),
  scrollBehavior(to) {
    if (to.hash) {
      return { el: to.hash, behavior: 'smooth' }
    }
    return { top: 0 }
  },
  routes: [
    {
      path: '/',
      name: 'overview',
      component: () => import('@/views/OverviewView.vue'),
    },
    {
      path: '/teams',
      name: 'teams',
      component: () => import('@/views/TeamsView.vue'),
    },
    {
      // Old team-detail links (pre-merge) still land somewhere sensible:
      // /teams now shows every team inline, deep-linked via #team-<id>.
      path: '/teams/:teamId',
      redirect: (to) => ({ name: 'teams', hash: `#team-${to.params.teamId}` }),
    },
    {
      path: '/members/:memberId',
      name: 'member-detail',
      component: () => import('@/views/MemberDetailView.vue'),
      props: true,
    },
    {
      path: '/goals/:goalId',
      name: 'goal-detail',
      component: () => import('@/views/GoalDetailView.vue'),
      props: true,
    },
    {
      path: '/:pathMatch(.*)*',
      name: 'not-found',
      component: () => import('@/views/NotFoundView.vue'),
    },
  ],
})

export default router
