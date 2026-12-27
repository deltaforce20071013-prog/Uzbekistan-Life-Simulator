# Android-only Development Workflow

## What can be done from a phone
- Create and edit C# source files in GitHub
- Review diffs and commit history
- Maintain documentation and data definitions
- Prepare small text-based configuration files

## What requires Unity Editor
- Generate and validate a complete Unity project
- Resolve and import Unity packages
- Create scenes, prefabs, materials, and physics components
- Import and inspect 3D models
- Configure Android Player Settings
- Build and profile an APK/AAB

Unity Editor is not an Android app. A phone-only workflow can prepare source code, but it cannot honestly claim a Unity project has been built or tested.

## Safe next step
When a desktop or managed cloud build environment is available, create a Unity 6 LTS URP project, copy these source files into matching Assets paths, install required packages, then compile and test incrementally.
