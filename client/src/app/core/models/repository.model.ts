export interface RepositoryOwner {
  login: string;
  avatarUrl: string;
  profileUrl: string;
}

export interface Repository {
  id: number;
  name: string;
  fullName: string;
  htmlUrl: string;
  description?: string | null;
  stars: number;
  forks: number;
  language?: string | null;
  openIssues: number;
  owner: RepositoryOwner;
  topics: string[];
  watchers: number;
  visibility: string;
  createdAt: string;
  updatedAt: string;
}
