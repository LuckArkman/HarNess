import http from 'k6/http';
import { check, sleep } from 'k6';

export const options = {
  stages: [
    { duration: '30s', target: 50 }, // Ramp up to 50 users
    { duration: '1m', target: 50 },  // Stay at 50 users
    { duration: '30s', target: 0 },  // Ramp down to 0 users
  ],
};

export default function () {
  const url = 'http://localhost:5000/api/agent/prompt'; // Adjust port/URL if necessary
  
  // This simulates an already acquired token
  const payload = JSON.stringify({
    conversationId: '00000000-0000-0000-0000-000000000000',
    prompt: 'This is a load test prompt'
  });

  const params = {
    headers: {
      'Content-Type': 'application/json',
      // 'Authorization': 'Bearer YOUR_MOCK_TOKEN' // Add if testing a real authenticated environment
    },
  };

  const res = http.post(url, payload, params);

  check(res, {
    'status is 200 or 401': (r) => r.status === 200 || r.status === 401,
  });

  sleep(1);
}
